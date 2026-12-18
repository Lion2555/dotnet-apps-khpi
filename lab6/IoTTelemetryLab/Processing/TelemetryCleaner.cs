using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Модуль базового очищення телеметрії від некоректних апаратних значень.
/// </summary>
public static class TelemetryCleaner
{
    private const double ErrorMarker = -999.0;

    /// <summary>
    /// Відфільтровує покази зі значенням NaN та маркером обриву контакту (-999.0).
    /// </summary>
    /// <param name="raw">Початковий потік «сирих» показів.</param>
    /// <returns>Послідовність валідних показів телеметрії.</returns>
    public static IEnumerable<TelemetryReading> RemoveInvalid(
        IEnumerable<TelemetryReading> raw)
    {
        return raw.Where(r =>
            !double.IsNaN(r.Value) &&
            r.Value != ErrorMarker);
    }
}