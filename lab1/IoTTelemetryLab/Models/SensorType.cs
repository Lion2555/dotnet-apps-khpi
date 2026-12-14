namespace IoTTelemetryLab.Models;

/// <summary>
/// Перелік типів IoT-датчиків, що підтримуються системою.
/// </summary>
public enum SensorType
{
    Temperature,
    Vibration,
    Voltage,
    SmokeLevel // Варіант 7: задимленість, %
}