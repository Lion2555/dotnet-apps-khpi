// Contracts/ReadingContracts.cs
namespace IoTTelemetryLab.Contracts;

/// <summary>
/// Поля Value і Room оголошені nullable, щоб їх валідував FluentValidation з українськими повідомленнями.
/// </summary>
public record CreateReadingRequest(double? Value, DateTime? Timestamp, string? Room);

public record ReadingResponse(int Id, int DeviceId, double Value, DateTime Timestamp, string Room);

public record RoomReadingsResponse(
    int DeviceId,
    string DeviceName,
    string Room,
    int Count,
    List<ReadingResponse> Readings);