// Controllers/TelemetryController.cs
using System.ComponentModel.DataAnnotations;
using FluentValidation;
using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Security;
using IoTTelemetryLab.Validation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/devices/{deviceId:int}/readings")]
[Authorize]
public class TelemetryController : ControllerBase
{
    private readonly ITelemetryRepository _repository;
    private readonly IValidator<CreateReadingRequest> _validator;
    private readonly ILogger<TelemetryController> _logger;

    public TelemetryController(
        ITelemetryRepository repository,
        IValidator<CreateReadingRequest> validator,
        ILogger<TelemetryController> logger)
    {
        _repository = repository;
        _validator = validator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReadingResponse>>> GetAll(
        int deviceId,
        [Range(1, 500, ErrorMessage = "Параметр take має бути в межах від 1 до 500.")] int take = 50,
        CancellationToken ct = default)
    {
        if (!await _repository.DeviceExistsAsync(deviceId, ct)) return NotFound();

        var records = await _repository.GetReadingsAsync(deviceId, take, ct);
        return records.Select(ToResponse).ToList();
    }

    [HttpGet("{readingId:int}")]
    public async Task<ActionResult<ReadingResponse>> GetById(int deviceId, int readingId, CancellationToken ct)
    {
        var record = await _repository.GetReadingAsync(deviceId, readingId, ct);
        if (record is null) return NotFound();
        return ToResponse(record);
    }

    [HttpPost]
    [Authorize(Policy = Policies.CanWriteReadings)]
    public async Task<ActionResult<ReadingResponse>> Create(
        int deviceId, CreateReadingRequest request, CancellationToken ct)
    {
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            validation.AddTo(ModelState);
            return ValidationProblem(ModelState);
        }

        // Варіант 7 — Завдання Б: точна перевірка доступу до приміщення
        if (!User.IsInRole(Roles.Admin) && !User.HasClaim("room", request.Room!))
        {
            _logger.LogWarning("Користувач {UserName} не має доступу до приміщення {Room}",
                User.Identity?.Name, request.Room);
            return Forbid();
        }

        if (!await _repository.DeviceExistsAsync(deviceId, ct)) return NotFound();

        var timestamp = request.Timestamp ?? DateTime.UtcNow;
        var record = await _repository.AddReadingAsync(
            deviceId, request.Value!.Value, timestamp, request.Room!, ct);

        _logger.LogInformation("Додано показ {ReadingId} пристрою {DeviceId} у приміщенні {Room}",
            record.Id, deviceId, record.Room);

        return CreatedAtAction(
            nameof(GetById),
            new { deviceId, readingId = record.Id },
            ToResponse(record));
    }

    // Варіант 7 (з ЛР5): покази пристрою в заданому приміщенні за останню добу
    [HttpGet("by-room")]
    public async Task<ActionResult<RoomReadingsResponse>> GetByRoom(
        int deviceId, string? room = null, CancellationToken ct = default)
    {
        var targetRoom = room ?? string.Empty;
        var device = await _repository.GetDeviceWithRoomRecordsLastDayAsync(deviceId, targetRoom, ct);
        if (device is null) return NotFound();

        var readings = device.Records.Select(ToResponse).ToList();
        return new RoomReadingsResponse(
            device.Id, device.Name, targetRoom, readings.Count, readings);
    }

    private static ReadingResponse ToResponse(TelemetryRecord r)
        => new(r.Id, r.DeviceId, r.Value, r.Timestamp, r.Room);
}