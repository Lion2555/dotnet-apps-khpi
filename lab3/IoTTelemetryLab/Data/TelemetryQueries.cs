namespace IoTTelemetryLab.Data;

/// <summary>
/// Аналітичні LINQ-запити до бази даних телеметрії (Варіант 7).
/// </summary>
public static class TelemetryQueries
{
    /// <summary>
    /// Варіант 7: повертає перелік приміщень, де зафіксовано задимленість вище заданого порога (20%),
    /// відсортований за алфавітом (Where, Select, Distinct, OrderBy) без .Include() та .AsNoTracking().
    /// </summary>
    public static void ShowRoomsAboveThreshold(AppDbContext context, double threshold = 20.0)
    {
        var rooms = context.Records
            .Where(r => r.Value > threshold && !string.IsNullOrEmpty(r.Room))
            .Select(r => r.Room)
            .Distinct()
            .OrderBy(room => room)
            .ToList();

        Console.WriteLine($"\n=== Приміщення із задимленістю > {threshold}% (за алфавітом) ===");

        if (rooms.Count == 0)
        {
            Console.WriteLine("  Немає даних.");
            return;
        }

        for (int i = 0; i < rooms.Count; i++)
        {
            var countInRoom = context.Records.Count(r => r.Room == rooms[i] && r.Value > threshold);
            Console.WriteLine($"  {i + 1}. {rooms[i]} (перевищень порогу: {countInRoom})");
        }
    }
}