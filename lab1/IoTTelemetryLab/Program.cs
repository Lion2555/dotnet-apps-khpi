using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Processing;

Console.OutputEncoding = Encoding.UTF8;

const string deviceId = "smoke-sensor-07";
const SensorType sensorType = SensorType.SmokeLevel;

// Діапазон 0..35 перекриває Normal (<=8), Warning (8..20] та Critical (>20)
var rawData = TelemetryGenerator.GenerateRawBatch(deviceId, count: 50, minValue: 0, maxValue: 35);
Console.WriteLine($"Отримано показів: {rawData.Count}");

// Базова частина: очищення від NaN і -999
var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();
Console.WriteLine($"Після очищення: {cleaned.Count}");

// Перевірка розподілу станів
int criticalCount = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Critical);
int warningCount = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Warning);
Console.WriteLine($"Критичних показів (>20%): {criticalCount}, попереджень (8-20%): {warningCount}");

// Варіативна аналітика (Варіант 7): 5 найвищих показів за спаданням
var top5 = TelemetryAnalytics.TopReadings(cleaned, count: 5).ToList();
Console.WriteLine("\nТоп-5 найвищих показів задимленості (%):");
for (int i = 0; i < top5.Count; i++)
{
    var r = top5[i];
    var status = StatusEvaluator.Evaluate(sensorType, r.Value);
    Console.WriteLine($"  {i + 1}. {r.Value:F2}% [{status}] ({r.Timestamp:HH:mm:ss})");
}