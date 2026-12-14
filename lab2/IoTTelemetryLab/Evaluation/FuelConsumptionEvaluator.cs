using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Стратегія оцінювання витрати палива (л/год) для Варіанта 7.
/// </summary>
public class FuelConsumptionEvaluator : ISensorEvaluator
{
    public SafetyStatus Evaluate(double value) => value switch
    {
        // Variant 7: fuel consumption above 15 L/h is Critical; above 10 up to 15 L/h is Warning.
        > 15 => SafetyStatus.Critical,
        > 10 and <= 15 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}