namespace IoTTelemetryLab.Contracts;

/// <summary>
/// Варіант 7 (Ендпоінт А): контракт відповіді з переліком приміщень, де задимленість перевищила поріг.
/// </summary>
public record RoomsExceedingResponse(
    double Threshold,
    int Count,
    List<string> Rooms);