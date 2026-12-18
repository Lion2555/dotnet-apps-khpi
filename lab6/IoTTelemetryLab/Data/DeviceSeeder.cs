using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Асинхронний сідер для наповнення бази даних через репозиторій.
/// </summary>
public static class DeviceSeeder
{
    private static readonly string[] Rooms = { "Кухня", "Склад", "Коридор" };

    public static async Task<int> SeedAsync(
        ITelemetryRepository repository,
        string deviceName,
        int readingCount,
        double minValue,
        double maxValue,
        CancellationToken ct = default)
    {
        var device = await repository.AddDeviceAsync(deviceName, ct);

        var raw = TelemetryGenerator.GenerateRawBatch(deviceName, readingCount, minValue, maxValue);
        var cleaned = TelemetryCleaner.RemoveInvalid(raw).ToList();

        var records = cleaned.Select(r => new TelemetryRecord
        {
            Value = r.Value,
            Timestamp = r.Timestamp,
            Room = Rooms[Random.Shared.Next(Rooms.Length)]
        }).ToList();

        await repository.AddReadingsAsync(device.Id, records, ct);
        return records.Count;
    }
}