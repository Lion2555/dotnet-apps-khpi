namespace IoTTelemetryLab.Models;

/// <summary>
/// Перелік типів IoT-датчиків, що підтримуються системою.
/// </summary>
public enum SensorType
{
    Temperature,
    Vibration,
    Voltage,
    SmokeLevel,      // ЛР1 (Варіант 7)
    FuelConsumption  // ЛР2 (Варіант 7): витрата палива, л/год
}