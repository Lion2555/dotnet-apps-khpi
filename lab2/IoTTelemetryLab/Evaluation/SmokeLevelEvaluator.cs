using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

public class SmokeLevelEvaluator : ISensorEvaluator
{
    public SafetyStatus Evaluate(double value) => value switch
    {
        > 20 => SafetyStatus.Critical,
        > 8 and <= 20 => SafetyStatus.Warning,
        _ => SafetyStatus.Normal
    };
}