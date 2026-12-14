using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Рівень небезпеки зафіксованого показу датчика.
/// </summary>
public enum SafetyStatus { Normal, Warning, Critical }

/// <summary>
/// Модуль оцінки стану датчика за пороговими значеннями через pattern matching.
/// </summary>
public static class StatusEvaluator
{
    /// <summary>
    /// Визначає рівень небезпеки показу залежно від типу датчика та виміряного значення.
    /// </summary>
    /// <param name="type">Тип датчика.</param>
    /// <param name="value">Виміряне значення величини.</param>
    /// <returns>Категорія стану: Normal, Warning або Critical.</returns>
    public static SafetyStatus Evaluate(SensorType type, double value) => type switch
    {
        SensorType.Temperature => value switch
        {
            < 0 or > 80 => SafetyStatus.Critical,
            >= 60 and <= 80 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        SensorType.Vibration => value switch
        {
            > 5.0 => SafetyStatus.Critical,
            > 2.5 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        SensorType.Voltage => value switch
        {
            < 200 or > 240 => SafetyStatus.Critical,
            < 210 or > 230 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        // Variant 7: smoke density above 20% indicates critical fire hazard; 8-20% is an early warning level.
        SensorType.SmokeLevel => value switch
        {
            > 20 => SafetyStatus.Critical,
            > 8 and <= 20 => SafetyStatus.Warning,
            _ => SafetyStatus.Normal
        },

        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };
}