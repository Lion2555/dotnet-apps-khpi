using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Monitoring.Subscribers;

/// <summary>
/// Індивідуальний підписник (Варіант 7): накопичує критичні покази у список для подальшого аналізу.
/// </summary>
public class CriticalHistorySubscriber
{
    private readonly List<TelemetryReading> _criticalReadings = new();

    public IReadOnlyList<TelemetryReading> CriticalReadings => _criticalReadings;

    public void OnStatusEvaluated(TelemetryReading reading, SafetyStatus status)
    {
        if (status == SafetyStatus.Critical)
        {
            _criticalReadings.Add(reading);
        }
    }
}