namespace IoTTelemetryLab.Data;

/// <summary>
/// Модуль читання списку пристроїв та їхніх показів із бази даних.
/// </summary>
public static class DeviceReader
{
    public static void Run(AppDbContext context)
    {
        var devices = context.Devices.OrderBy(d => d.Id).ToList();
        if (devices.Count == 0)
        {
            Console.WriteLine("У базі ще немає жодного сенсора. Спочатку наповніть базу.");
            return;
        }

        Console.WriteLine("\n=== Сенсори в базі даних ===");
        foreach (var device in devices)
        {
            var count = context.Records.Count(r => r.DeviceId == device.Id);
            Console.WriteLine($"  [{device.Id}] {device.Name} (показів: {count})");
        }

        while (true)
        {
            Console.Write("\nВведіть Id сенсора для перегляду показів (порожній рядок - назад): ");
            var input = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(input)) break;

            if (!int.TryParse(input, out var id))
            {
                Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
                continue;
            }

            var selected = context.Devices.FirstOrDefault(d => d.Id == id);
            if (selected is null)
            {
                Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
                continue;
            }

            var readings = context.Records
                .Where(r => r.DeviceId == selected.Id)
                .OrderBy(r => r.Timestamp)
                .ToList();

            Console.WriteLine($"\n--- Покази сенсора '{selected.Name}' (показано перші 15 із {readings.Count}) ---");
            if (readings.Count == 0)
            {
                Console.WriteLine("  Показів немає.");
            }
            else
            {
                for (var i = 0; i < Math.Min(15, readings.Count); i++)
                {
                    var r = readings[i];
                    Console.WriteLine($"  {i + 1,3}. {r.Timestamp:yyyy-MM-dd HH:mm:ss}  {r.Value,6:F2}%  [{r.Room}]");
                }
            }
            Console.WriteLine($"Усього показів у базі для цього сенсора: {readings.Count}");
        }
    }
}