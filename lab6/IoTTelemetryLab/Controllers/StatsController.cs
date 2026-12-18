// Controllers/StatsController.cs (додано [Authorize] на клас)
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/stats")]
[Authorize]
public class StatsController : ControllerBase
{
    private readonly ITelemetryRepository _repository;

    public StatsController(ITelemetryRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("rooms/exceeding")]
    public async Task<ActionResult<RoomsExceedingResponse>> GetRoomsExceeding(
        double threshold = 20.0, CancellationToken ct = default)
    {
        var rooms = await _repository.GetRoomsAboveThresholdAsync(threshold, ct);
        return new RoomsExceedingResponse(threshold, rooms.Count, rooms);
    }
}