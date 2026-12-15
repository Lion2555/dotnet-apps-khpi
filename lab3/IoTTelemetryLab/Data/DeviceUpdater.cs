namespace IoTTelemetryLab.Data;

/// <summary>
/// Модуль оновлення даних пристрою в базі даних.
/// </summary>
public static class DeviceUpdater
{
    private const int MaxNameLength = 100;

    public static void Run(AppDbContext context)
    {
        while (true)
        {
            var devices = context.Devices.OrderBy(d => d.Id).ToList();
            if (devices.Count == 0)
            {
                Console.WriteLine("У базі ще немає жодного сенсора.");
                return;
            }

            Console.WriteLine("\n=== Сенсори в базі даних ===");
            foreach (var d in devices)
            {
                Console.WriteLine($"  [{d.Id}] {d.Name}");
            }

            Console.Write("\nВведіть Id сенсора для перейменування (порожній рядок - назад): ");
            var idInput = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(idInput)) break;

            if (!int.TryParse(idInput, out var id))
            {
                Console.WriteLine("  Потрібно ввести число - Id зі списку вище.");
                continue;
            }

            var device = context.Devices.FirstOrDefault(d => d.Id == id);
            if (device is null)
            {
                Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
                continue;
            }

            Console.WriteLine($"  Поточна назва: '{device.Name}'");
            Console.Write("  Нова назва (порожній рядок - скасувати): ");
            var newName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(newName))
            {
                Console.WriteLine("  Перейменування скасовано.");
                continue;
            }

            if (newName.Length > MaxNameLength)
            {
                Console.WriteLine($"  Назва задовга: максимум {MaxNameLength} символів.");
                continue;
            }

            if (newName == device.Name)
            {
                Console.WriteLine("  Нова назва збігається з поточною, змін немає.");
                continue;
            }

            var nameTaken = context.Devices.Any(d => d.Name == newName && d.Id != id);
            if (nameTaken)
            {
                Console.WriteLine($"  Сенсор з назвою '{newName}' уже існує.");
                continue;
            }

            var oldName = device.Name;
            device.Name = newName;
            context.SaveChanges();
            Console.WriteLine($"  Готово: '{oldName}' -> '{device.Name}'");
        }
    }
}