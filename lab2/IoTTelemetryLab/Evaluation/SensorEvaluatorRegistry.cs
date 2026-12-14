using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Реєстр стратегій оцінювання показів за типом датчика.
/// </summary>
public class SensorEvaluatorRegistry
{
    private readonly Dictionary<SensorType, ISensorEvaluator> _evaluators = new();

    private sealed class FuncEvaluatorAdapter : ISensorEvaluator
    {
        private readonly Func<double, SafetyStatus> _evaluatorFunc;

        public FuncEvaluatorAdapter(Func<double, SafetyStatus> evaluatorFunc)
        {
            _evaluatorFunc = evaluatorFunc;
        }

        public SafetyStatus Evaluate(double value) => _evaluatorFunc(value);
    }

    public void Register(SensorType type, ISensorEvaluator evaluator)
    {
        _evaluators[type] = evaluator;
    }

    // Завдання Б, п. 1: перевантажений метод Register для делегата Func
    public void Register(SensorType type, Func<double, SafetyStatus> evaluatorFunc)
    {
        ArgumentNullException.ThrowIfNull(evaluatorFunc);
        _evaluators[type] = new FuncEvaluatorAdapter(evaluatorFunc);
    }

    public SafetyStatus Evaluate(SensorType type, double value)
    {
        if (!_evaluators.TryGetValue(type, out var evaluator))
        {
            throw new InvalidOperationException($"Немає зареєстрованого оцінювача для типу {type}");
        }
        return evaluator.Evaluate(value);
    }
}