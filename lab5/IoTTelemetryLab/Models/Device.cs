namespace IoTTelemetryLab.Models;

/// <summary>
/// Сутність IoT-пристрою (сенсора) в реляційній базі даних.
/// </summary>
public class Device
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<TelemetryRecord> Records { get; set; } = new();
}