using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Processing;

/// <summary>
/// Модуль статистичної та індивідуальної аналітики очищених показів телеметрії.
/// </summary>
public static class TelemetryAnalytics
{
    /// <summary>
    /// Підраховує кількість показів із заданим рівнем небезпеки.
    /// </summary>
    /// <param name="readings">Очищені покази датчика.</param>
    /// <param name="type">Тип датчика.</param>
    /// <param name="target">Цільовий статус для підрахунку.</param>
    /// <returns>Кількість показів із вказаним статусом.</returns>
    public static int CountByStatus(
        IEnumerable<TelemetryReading> readings,
        SensorType type,
        SafetyStatus target)
    {
        return readings.Count(r => StatusEvaluator.Evaluate(type, r.Value) == target);
    }

    /// <summary>
    /// Обчислює ковзне середнє за вікном із заданої кількості показів.
    /// </summary>
    /// <param name="readings">Очищені покази датчика.</param>
    /// <param name="windowSize">Розмір ковзного вікна.</param>
    /// <returns>Послідовність середніх значень для кожного вікна.</returns>
    public static IEnumerable<double> MovingAverage(
        IEnumerable<TelemetryReading> readings, int windowSize)
    {
        var values = readings.Select(r => r.Value).ToList();

        for (int i = 0; i <= values.Count - windowSize; i++)
        {
            yield return values.Skip(i).Take(windowSize).Average();
        }
    }

    // Variant 7: returns top-N highest smoke readings sorted descending using LINQ OrderByDescending and Take.
    /// <summary>
    /// Повертає задану кількість найвищих показів задимленості, відсортованих за спаданням.
    /// </summary>
    /// <param name="readings">Послідовність очищених показів датчика.</param>
    /// <param name="count">Кількість найвищих показів у вибірці.</param>
    /// <returns>Колекція топ-N показів у порядку спадання значення.</returns>
    public static IEnumerable<TelemetryReading> TopReadings(
        IEnumerable<TelemetryReading> readings, int count)
    {
        return readings
            .OrderByDescending(r => r.Value)
            .Take(count);
    }
}