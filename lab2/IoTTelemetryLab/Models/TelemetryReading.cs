namespace IoTTelemetryLab.Models;

/// <summary>
/// Незмінна модель разового показу IoT-датчика.
/// </summary>
/// <param name="DeviceId">Унікальний ідентифікатор датчика.</param>
/// <param name="Value">Виміряне значення фізичної величини.</param>
/// <param name="Timestamp">Часова мітка фіксації показу (UTC).</param>
public readonly record struct TelemetryReading(
    string DeviceId,
    double Value,
    DateTime Timestamp);