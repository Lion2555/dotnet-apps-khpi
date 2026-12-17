using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

/// <summary>
/// Контролер агрегованої статистики телеметрії (Варіант 7 — Ендпоінт А).
/// </summary>
[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly ITelemetryRepository _repository;

    public StatsController(ITelemetryRepository repository)
    {
        _repository = repository;
    }

    // Варіант 7 — Ендпоінт А: приміщення з показом вище порога, за алфавітом
    // GET api/stats/rooms/exceeding?threshold=20
    [HttpGet("rooms/exceeding")]
    public async Task<ActionResult<RoomsExceedingResponse>> GetRoomsExceeding(
        double threshold = 20.0, CancellationToken ct = default)
    {
        var rooms = await _repository.GetRoomsAboveThresholdAsync(threshold, ct);
        return new RoomsExceedingResponse(threshold, rooms.Count, rooms);
    }
}