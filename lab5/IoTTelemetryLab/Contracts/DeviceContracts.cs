namespace IoTTelemetryLab.Contracts;

/// <summary>
/// Контракт вхідного запиту для створення або перейменування пристрою.
/// </summary>
public record DeviceNameRequest(string Name);