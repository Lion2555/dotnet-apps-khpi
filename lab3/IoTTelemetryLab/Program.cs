using System.Text;
using IoTTelemetryLab.Data;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

const int SensorCount = 5;
const int ReadingCount = 50;
// Варіант 7 (Задимленість, %): діапазон генерації 0..40
const double MinValue = 0;
const double MaxValue = 40;

using var context = new AppDbContext();

while (true)
{
    Console.WriteLine("\n================ IoTTelemetryLab (EF Core + SQLite) ================");
    Console.WriteLine("1. Create: наповнити базу 5 сенсорами (~50 показів кожен, 0..40%)");
    Console.WriteLine("2. Read: переглянути сенсори та їхні покази");
    Console.WriteLine("3. Update: перейменувати сенсор");
    Console.WriteLine("4. Delete: видалити сенсор (каскадно з показами)");
    Console.WriteLine("5. Delete: видалити покази за умовою");
    Console.WriteLine("6. Варіант 7: перелік приміщень із показом > 20% (за алфавітом)");
    Console.WriteLine("0. Вихід");
    Console.Write("Оберіть дію: ");

    var choice = Console.ReadLine()?.Trim();
    switch (choice)
    {
        case "1":
            Console.WriteLine("\n=== Наповнення бази ===");
            for (int i = 1; i <= SensorCount; i++)
            {
                var name = $"smoke-sensor-{i:D2}";
                if (context.Devices.Any(d => d.Name == name))
                {
                    Console.WriteLine($"  '{name}' уже є в базі, пропускаємо.");
                    continue;
                }
                DeviceSeeder.SeedDevice(context, name, ReadingCount, MinValue, MaxValue);
                var saved = context.Records.Count(r => r.Device.Name == name);
                Console.WriteLine($"  '{name}': згенеровано {ReadingCount}, збережено {saved}");
            }
            break;

        case "2":
            DeviceReader.Run(context);
            break;

        case "3":
            DeviceUpdater.Run(context);
            break;

        case "4":
            DeviceDeleter.DeleteDeviceCascade(context);
            break;

        case "5":
            DeviceDeleter.DeleteRecordsByCondition(context);
            break;

        case "6":
            TelemetryQueries.ShowRoomsAboveThreshold(context, threshold: 20.0);
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Невідома команда.");
            break;
    }
}