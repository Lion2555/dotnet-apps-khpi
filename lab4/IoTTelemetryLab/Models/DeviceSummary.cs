namespace IoTTelemetryLab.Models;

/// <summary>
/// Незмінна проєкція зведеної інформації про пристрій та кількість його показів.
/// </summary>
public record DeviceSummary(int Id, string Name, int RecordsCount);