using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Settings;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// ===== ФАЗА 1. РЕЄСТРАЦІЯ СЛУЖБ =====
var builder = Host.CreateApplicationBuilder(args);

var csb = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Не знайдено ConnectionStrings:Default в appsettings.json"));
csb.DataSource = Path.Combine(AppContext.BaseDirectory, csb.DataSource);

builder.Services.AddDbContext<AppDbContext>(options => options
    .UseSqlite(csb.ConnectionString)
    .LogTo(SqlCommandCounter.OnLog,
        new[] { DbLoggerCategory.Database.Command.Name },
        LogLevel.Information));

builder.Services.AddScoped<ITelemetryRepository, TelemetryRepository>();
builder.Services.Configure<TelemetrySettings>(builder.Configuration.GetSection("Telemetry"));

// ===== ФАЗА 2. ПОБУДОВА =====
using var host = builder.Build();

// ===== ФАЗА 3. ВИКОРИСТАННЯ =====
using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

await services.GetRequiredService<AppDbContext>().Database.MigrateAsync();

var repository = services.GetRequiredService<ITelemetryRepository>();
var settings = services.GetRequiredService<IOptions<TelemetrySettings>>().Value;

// Наповнення (лише якщо база порожня)
if ((await repository.GetAllDevicesAsync()).Count == 0)
{
    foreach (var name in new[] { "smoke-07", "smoke-12", "smoke-19" })
    {
        var saved = await DeviceSeeder.SeedAsync(
            repository, name, settings.ReadingCount, settings.MinValue, settings.MaxValue);
        Console.WriteLine($"Створено '{name}'. Згенеровано: {settings.ReadingCount}, збережено: {saved}");
    }
}

// === Демонстрація 1: N+1 ===
Console.WriteLine("\n--- N+1 ---");
SqlCommandCounter.Reset();
var devices = await repository.GetAllDevicesAsync();
foreach (var d in devices)
{
    var count = await repository.CountRecordsAsync(d.Id);
    Console.WriteLine($"  {d.Name}: {count}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 2: Проєкція ===
Console.WriteLine("\n--- Проєкція ---");
SqlCommandCounter.Reset();
var summaries = await repository.GetSummariesAsync();
foreach (var s in summaries)
{
    Console.WriteLine($"  {s.Name}: {s.RecordsCount}");
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 3: Include ===
Console.WriteLine("\n--- Include ---");
SqlCommandCounter.Reset();
var withRecords = await repository.GetDeviceWithRecordsAsync(summaries[0].Id);
Console.WriteLine($"  '{withRecords?.Name}': показів {withRecords?.Records.Count}, SQL-команд: {SqlCommandCounter.Count}");

// === Демонстрація 4: CRUD через репозиторій ===
Console.WriteLine("\n--- CRUD ---");
var temp = await repository.AddDeviceAsync("temp-sensor");
await repository.RenameDeviceAsync(temp.Id, "temp-sensor-renamed");
Console.WriteLine($"  Видалено тимчасовий пристрій: {await repository.DeleteDeviceAsync(temp.Id)}");

// === Варіант 7 — Метод А: приміщення з показом > 20% ===
Console.WriteLine("\n--- Варіант 7 (Метод А): приміщення із задимленістю > 20% ---");
SqlCommandCounter.Reset();
var hotRooms = await repository.GetRoomsAboveThresholdAsync(20.0);
if (hotRooms.Count == 0)
{
    Console.WriteLine("  Немає даних.");
}
else
{
    Console.WriteLine("  Приміщення (за алфавітом): " + string.Join(", ", hotRooms));
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// === Варіант 7 — Метод Б: пристрій із показами вказаного приміщення за останню добу ===
Console.WriteLine("\n--- Варіант 7 (Метод Б): Include з фільтром за приміщенням і добою ---");
const string targetRoom = "Кухня";
SqlCommandCounter.Reset();
var roomDevice = await repository.GetDeviceWithRoomRecordsLastDayAsync(summaries[0].Id, targetRoom);
if (roomDevice is null)
{
    Console.WriteLine("  Пристрій не знайдено.");
}
else
{
    Console.WriteLine($"  Пристрій '{roomDevice.Name}', приміщення '{targetRoom}': знайдено {roomDevice.Records.Count} показів за останню добу.");
    foreach (var r in roomDevice.Records.Take(3))
    {
        Console.WriteLine($"    {r.Timestamp:yyyy-MM-dd HH:mm:ss} -> {r.Value:F2}%");
    }
}
Console.WriteLine($"  SQL-команд: {SqlCommandCounter.Count}");

// Перевірка порожньої вибірки без винятків
SqlCommandCounter.Reset();
var emptyRoomDevice = await repository.GetDeviceWithRoomRecordsLastDayAsync(summaries[0].Id, "Підвал");
Console.WriteLine($"  Перевірка неіснуючого приміщення ('Підвал'): показів = {emptyRoomDevice?.Records.Count ?? 0}, SQL-команд: {SqlCommandCounter.Count}");