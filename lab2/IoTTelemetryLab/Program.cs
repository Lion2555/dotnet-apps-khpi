using System.Text;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Evaluation;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Monitoring;
using IoTTelemetryLab.Monitoring.Subscribers;
using IoTTelemetryLab.Processing;

Console.OutputEncoding = Encoding.UTF8;

const string deviceId = "fuel-sensor-07";
const SensorType sensorType = SensorType.FuelConsumption;

// 1. Тестові значення для порівняння Strategy-класу та Func (Завдання А і Б)
double[] testValues = { 5.0, 10.0, 12.5, 15.0, 18.0, 22.5 };

var strategyRegistry = EvaluatorSetup.CreateDefaultRegistry();
strategyRegistry.Register(sensorType, new FuelConsumptionEvaluator());

var funcRegistry = EvaluatorSetup.CreateDefaultRegistry();
funcRegistry.Register(sensorType, value => value switch
{
    > 15 => SafetyStatus.Critical,
    > 10 and <= 15 => SafetyStatus.Warning,
    _ => SafetyStatus.Normal
});

var strategyResults = testValues.Select(v => strategyRegistry.Evaluate(sensorType, v)).ToList();
var funcResults = testValues.Select(v => funcRegistry.Evaluate(sensorType, v)).ToList();

Console.WriteLine("Strategy and Func comparison:");
for (int i = 0; i < testValues.Length; i++)
{
    Console.WriteLine($"  {testValues[i],5:F1} L/h -> Strategy: {strategyResults[i],-8} | Func: {funcResults[i]}");
}
Console.WriteLine($"\nResults are equal: {strategyResults.SequenceEqual(funcResults)}\n");

// 2. Моніторинг потоку телеметрії з multicast-подією та підписниками
var monitor = new TelemetryMonitor(strategyRegistry, sensorType);
var counter = new CriticalCounterSubscriber();
var history = new CriticalHistorySubscriber();

monitor.OnStatusEvaluated += ConsoleAlertSubscriber.OnStatusEvaluated;
monitor.OnStatusEvaluated += counter.OnStatusEvaluated;
monitor.OnStatusEvaluated += history.OnStatusEvaluated;

// Діапазон 2..24 л/год перекриває Normal (<=10), Warning (10..15] та Critical (>15)
var rawData = TelemetryGenerator.GenerateRawBatch(deviceId, count: 50, minValue: 2, maxValue: 24);
var cleaned = TelemetryCleaner.RemoveInvalid(rawData).ToList();

Console.WriteLine($"Received readings: {rawData.Count}");
Console.WriteLine($"Readings after cleaning: {cleaned.Count}");

foreach (var reading in cleaned)
{
    monitor.Process(reading);
}

int analyticsCritical = TelemetryAnalytics.CountByStatus(cleaned, sensorType, SafetyStatus.Critical, strategyRegistry);

Console.WriteLine($"\nCritical readings counted by subscriber: {counter.CriticalCount}");
Console.WriteLine($"Critical readings counted by analytics:  {analyticsCritical}");

// 3. Подальший аналіз накопичених критичних показів (Варіант 7)
Console.WriteLine($"\nAccumulated in CriticalHistorySubscriber list: {history.CriticalReadings.Count}");
if (history.CriticalReadings.Count > 0)
{
    double avgCritical = history.CriticalReadings.Average(r => r.Value);
    double maxCritical = history.CriticalReadings.Max(r => r.Value);
    Console.WriteLine($"Critical readings analysis -> Average: {avgCritical:F2} L/h | Max: {maxCritical:F2} L/h");
}