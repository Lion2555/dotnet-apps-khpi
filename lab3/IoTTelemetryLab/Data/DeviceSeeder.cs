using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Клас для наповнення бази даних новими пристроями та очищеними показами телеметрії.
/// </summary>
public static class DeviceSeeder
{
    // Варіант 7: можливі значення приміщення
    private static readonly string[] Rooms = { "Кухня", "Склад", "Коридор" };

    public static void SeedDevice(
        AppDbContext context,
        string deviceName,
        int readingCount,
        double minValue,
        double maxValue)
    {
        var device = new Device { Name = deviceName };
        context.Devices.Add(device);
        context.SaveChanges();

        var rawData = TelemetryGenerator.GenerateRawBatch(deviceName, readingCount, minValue, maxValue);
        var cleaned = TelemetryCleaner.RemoveInvalid(rawData);

        foreach (var reading in cleaned)
        {
            device.Records.Add(new TelemetryRecord
            {
                Value = reading.Value,
                Timestamp = reading.Timestamp,
                Room = Rooms[Random.Shared.Next(Rooms.Length)],
                DeviceId = device.Id
            });
        }

        context.SaveChanges();
    }
}