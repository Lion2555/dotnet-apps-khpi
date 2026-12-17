namespace IoTTelemetryLab.Contracts;

/// <summary>
/// Контракт вхідного запиту для додавання нового показу телеметрії.
/// </summary>
public record CreateReadingRequest(double Value, DateTime? Timestamp);

/// <summary>
/// Зовнішній контракт одного показу телеметрії (без навігаційних властивостей EF Core).
/// </summary>
public record ReadingResponse(int Id, int DeviceId, double Value, DateTime Timestamp);

/// <summary>
/// Варіант 7 (Ендпоінт Б): контракт відповіді з показами пристрою в заданому приміщенні за останню добу.
/// </summary>
public record RoomReadingsResponse(
    int DeviceId,
    string DeviceName,
    string Room,
    int Count,
    List<ReadingResponse> Readings);