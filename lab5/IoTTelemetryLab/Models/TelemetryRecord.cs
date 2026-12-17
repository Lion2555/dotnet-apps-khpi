namespace IoTTelemetryLab.Models;

/// <summary>
/// Сутність одного запису телеметрії в базі даних.
/// </summary>
public class TelemetryRecord
{
    public int Id { get; set; }
    public double Value { get; set; }
    public DateTime Timestamp { get; set; }
    public string Room { get; set; } = string.Empty; // Варіант 7: приміщення
    public int DeviceId { get; set; }
    public Device Device { get; set; } = null!;
}