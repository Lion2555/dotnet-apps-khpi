namespace IoTTelemetryLab.Settings;

/// <summary>
/// Налаштування генерації телеметрії, що прив'язуються до секції Telemetry з appsettings.json.
/// </summary>
public class TelemetrySettings
{
    public int ReadingCount { get; set; } = 50;
    public double MinValue { get; set; } = 0;
    public double MaxValue { get; set; } = 40;
}