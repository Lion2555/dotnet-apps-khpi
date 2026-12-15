using System.Globalization;
using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Модуль каскадного видалення пристрою та умовного видалення записів телеметрії.
/// </summary>
public static class DeviceDeleter
{
    public static void DeleteDeviceCascade(AppDbContext context)
    {
        while (true)
        {
            var devices = context.Devices.OrderBy(d => d.Id).ToList();
            if (devices.Count == 0)
            {
                Console.WriteLine("У базі немає жодного сенсора.");
                return;
            }

            Console.WriteLine("\n=== Сенсори в базі даних ===");
            foreach (var d in devices)
            {
                var count = context.Records.Count(r => r.DeviceId == d.Id);
                Console.WriteLine($"  [{d.Id}] {d.Name} (показів: {count})");
            }

            Console.Write("\nВведіть Id сенсора для видалення (порожній рядок - назад): ");
            var idInput = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(idInput)) break;

            if (!int.TryParse(idInput, out var id))
            {
                Console.WriteLine("  Потрібно ввести число.");
                continue;
            }

            var device = context.Devices.FirstOrDefault(d => d.Id == id);
            if (device is null)
            {
                Console.WriteLine($"  Сенсора з Id={id} у базі немає.");
                continue;
            }

            var recordsCount = context.Records.Count(r => r.DeviceId == id);
            Console.WriteLine($"  Буде видалено сенсор '{device.Name}' та {recordsCount} пов'язаних показів.");
            Console.Write("  Підтвердити видалення? (y/n): ");
            var confirm = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (confirm != "y")
            {
                Console.WriteLine("  Видалення скасовано.");
                continue;
            }

            var totalBefore = context.Records.Count();
            var deviceName = device.Name;

            context.Devices.Remove(device);
            context.SaveChanges();

            var totalAfter = context.Records.Count();
            var ownRecordsLeft = context.Records.Count(r => r.DeviceId == id);
            var orphans = context.Records.Count(r => !context.Devices.Any(d => d.Id == r.DeviceId));

            Console.WriteLine($"\n  Сенсор '{deviceName}' видалено.");
            Console.WriteLine($"  Усього показів у базі: було {totalBefore}, стало {totalAfter} (видалено {totalBefore - totalAfter}).");
            Console.WriteLine($"  Записів без батьківського сенсора (сиріт): {orphans}.");
            Console.WriteLine(ownRecordsLeft == 0 && orphans == 0
                ? "  Цілісність бази збережено."
                : "  УВАГА: виявлено порушення цілісності!");
        }
    }

    public static void DeleteRecordsByCondition(AppDbContext context)
    {
        while (true)
        {
            var devices = context.Devices.OrderBy(d => d.Id).ToList();
            if (devices.Count == 0)
            {
                Console.WriteLine("У базі немає жодного сенсора.");
                return;
            }

            Console.WriteLine("\n=== Сенсори в базі даних ===");
            foreach (var d in devices)
            {
                var count = context.Records.Count(r => r.DeviceId == d.Id);
                Console.WriteLine($"  [{d.Id}] {d.Name} (показів: {count})");
            }

            Console.Write("\nId сенсора (0 - усі сенсори, порожній рядок - назад): ");
            var scopeInput = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(scopeInput)) break;

            if (!int.TryParse(scopeInput, out var scopeId))
            {
                Console.WriteLine("  Потрібно ввести число.");
                continue;
            }

            IQueryable<TelemetryRecord> query = context.Records;
            string scopeTitle = "усіх сенсорів";

            if (scopeId != 0)
            {
                var selected = devices.FirstOrDefault(d => d.Id == scopeId);
                if (selected is null)
                {
                    Console.WriteLine($"  Сенсора з Id={scopeId} у базі немає.");
                    continue;
                }
                query = query.Where(r => r.DeviceId == scopeId);
                scopeTitle = $"сенсора '{selected.Name}'";
            }

            Console.WriteLine("\nУмова видалення показів:");
            Console.WriteLine("  1 - значення нижче порога (<)");
            Console.WriteLine("  2 - значення вище порога (>)");
            Console.WriteLine("  3 - значення в діапазоні [від; до]");
            Console.Write("Оберіть умову (1-3): ");
            var choice = Console.ReadLine()?.Trim();
            string conditionTitle;

            switch (choice)
            {
                case "1":
                    if (!TryReadDouble("  Поріг (<): ", out var below)) continue;
                    query = query.Where(r => r.Value < below);
                    conditionTitle = $"значення < {below.ToString(CultureInfo.InvariantCulture)}";
                    break;
                case "2":
                    if (!TryReadDouble("  Поріг (>): ", out var above)) continue;
                    query = query.Where(r => r.Value > above);
                    conditionTitle = $"значення > {above.ToString(CultureInfo.InvariantCulture)}";
                    break;
                case "3":
                    if (!TryReadDouble("  Нижня межа: ", out var min)) continue;
                    if (!TryReadDouble("  Верхня межа: ", out var max)) continue;
                    if (min > max)
                    {
                        Console.WriteLine("  Нижня межа не може бути більшою за верхню.");
                        continue;
                    }
                    query = query.Where(r => r.Value >= min && r.Value <= max);
                    conditionTitle = $"від {min.ToString(CultureInfo.InvariantCulture)} до {max.ToString(CultureInfo.InvariantCulture)}";
                    break;
                default:
                    Console.WriteLine("  Невідома умова.");
                    continue;
            }

            var matchCount = query.Count();
            if (matchCount == 0)
            {
                Console.WriteLine("\n  Покази за цією умовою не знайдено.");
                continue;
            }

            Console.WriteLine($"\n  Знайдено показів: {matchCount} ({scopeTitle}; {conditionTitle})");
            Console.Write($"  Видалити {matchCount} показів? (y/n): ");
            if (Console.ReadLine()?.Trim().ToLowerInvariant() != "y")
            {
                Console.WriteLine("  Видалення скасовано.");
                continue;
            }

            var totalBefore = context.Records.Count();
            var toDelete = query.ToList();
            context.Records.RemoveRange(toDelete);
            context.SaveChanges();

            var totalAfter = context.Records.Count();
            var stillMatching = query.Count();
            Console.WriteLine($"  Видалено показів: {totalBefore - totalAfter}. Залишилось за умовою: {stillMatching}.");
        }
    }

    private static bool TryReadDouble(string prompt, out double value)
    {
        Console.Write(prompt);
        var text = Console.ReadLine()?.Trim().Replace(',', '.');
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            Console.WriteLine("  Потрібно ввести число (наприклад, 20.5).");
            return false;
        }
        return true;
    }
}