using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Генератор тестового потоку «сирих» телеметричних показів з імітацією апаратних збоїв.
/// </summary>
public static class TelemetryGenerator
{
    /// <summary>
    /// Генерує пакет тестових вимірювань у заданому діапазоні з ~10% помилкових значень (-999 або NaN).
    /// </summary>
    /// <param name="deviceId">Ідентифікатор пристрою.</param>
    /// <param name="count">Кількість показів для генерації.</param>
    /// <param name="minValue">Мінімальне коректне значення величини.</param>
    /// <param name="maxValue">Максимальне коректне значення величини.</param>
    /// <returns>Список згенерованих показів телеметрії.</returns>
    public static List<TelemetryReading> GenerateRawBatch(
        string deviceId, int count, double minValue, double maxValue)
    {
        var random = new Random();
        var readings = new List<TelemetryReading>();
        var baseTime = DateTime.UtcNow;

        for (int i = 0; i < count; i++)
        {
            // ~10% показів імітують обрив контакту (-999.0) або шум АЦП (NaN)
            double value = random.NextDouble() < 0.1
                ? (random.Next(2) == 0 ? -999.0 : double.NaN)
                : Math.Round(minValue + random.NextDouble() * (maxValue - minValue), 2);

            readings.Add(new TelemetryReading(
                DeviceId: deviceId,
                Value: value,
                Timestamp: baseTime.AddSeconds(i * 5)));
        }

        return readings;
    }
}