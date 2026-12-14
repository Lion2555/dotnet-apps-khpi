using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Evaluation;

/// <summary>
/// Фабрика початкової конфігурації стандартних стратегій оцінювання.
/// </summary>
public static class EvaluatorSetup
{
    public static SensorEvaluatorRegistry CreateDefaultRegistry()
    {
        var registry = new SensorEvaluatorRegistry();

        registry.Register(SensorType.Temperature, new TemperatureEvaluator());
        registry.Register(SensorType.Vibration, new VibrationEvaluator());
        registry.Register(SensorType.Voltage, new VoltageEvaluator());
        registry.Register(SensorType.SmokeLevel, new SmokeLevelEvaluator());

        return registry;
    }
}