using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Інтерфейс-контракт стратегії оцінювання стану датчика.
/// </summary>
public interface ISensorEvaluator
{
    SafetyStatus Evaluate(double value);
}