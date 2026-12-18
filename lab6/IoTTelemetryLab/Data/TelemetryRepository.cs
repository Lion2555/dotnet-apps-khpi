using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Асинхронна реалізація репозиторію телеметрії поверх EF Core.
/// </summary>
public class TelemetryRepository : ITelemetryRepository
{
    private readonly AppDbContext _context;

    public TelemetryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Device> AddDeviceAsync(string name, CancellationToken ct = default)
    {
        var device = new Device { Name = name };
        _context.Devices.Add(device);
        await _context.SaveChangesAsync(ct);
        return device;
    }

    public async Task AddReadingsAsync(int deviceId, IEnumerable<TelemetryRecord> readings, CancellationToken ct = default)
    {
        var list = readings.ToList();
        foreach (var r in list)
        {
            r.DeviceId = deviceId;
        }
        _context.Records.AddRange(list);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default)
        => await _context.Devices
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

    public async Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default)
        => await _context.Devices
            .Include(d => d.Records)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default)
        => await _context.Devices
            .OrderBy(d => d.Id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .ToListAsync(ct);

    public async Task<bool> RenameDeviceAsync(int id, string newName, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null) return false;

        device.Name = newName;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null) return false;

        _context.Devices.Remove(device);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    // === Методи для Web API (ЛР5) ===

    public async Task<bool> DeviceExistsAsync(int id, CancellationToken ct = default)
        => await _context.Devices.AnyAsync(d => d.Id == id, ct);

    public async Task<bool> DeviceNameExistsAsync(string name, int? exceptId = null, CancellationToken ct = default)
    {
        var query = _context.Devices.Where(d => d.Name == name);

        if (exceptId is not null)
        {
            query = query.Where(d => d.Id != exceptId.Value); // не вважати конфліктом сам пристрій
        }

        return await query.AnyAsync(ct);
    }

    public async Task<DeviceSummary?> GetSummaryAsync(int id, CancellationToken ct = default)
        => await _context.Devices
            .Where(d => d.Id == id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .FirstOrDefaultAsync(ct);

    public async Task<List<TelemetryRecord>> GetReadingsAsync(int deviceId, int take, CancellationToken ct = default)
        => await _context.Records
            .AsNoTracking()
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.Timestamp)
            .Take(take)
            .ToListAsync(ct);

    public async Task<TelemetryRecord?> GetReadingAsync(int deviceId, int readingId, CancellationToken ct = default)
        => await _context.Records
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.DeviceId == deviceId && r.Id == readingId, ct);

    public async Task<TelemetryRecord> AddReadingAsync(
    int deviceId, double value, DateTime timestamp, string room, CancellationToken ct = default)
    {
        var record = new TelemetryRecord
        {
            DeviceId = deviceId,
            Value = value,
            Timestamp = timestamp,
            Room = room
        };
        _context.Records.Add(record);
        await _context.SaveChangesAsync(ct);
        return record;
    }

    // === Варіант 7 ===

    public async Task<List<string>> GetRoomsAboveThresholdAsync(
        double threshold = 20.0, CancellationToken ct = default)
    {
        return await _context.Records
            .Where(r => r.Value > threshold && !string.IsNullOrEmpty(r.Room))
            .Select(r => r.Room)
            .Distinct()
            .OrderBy(room => room)
            .ToListAsync(ct);
    }

    public async Task<Device?> GetDeviceWithRoomRecordsLastDayAsync(
        int deviceId, string room, CancellationToken ct = default)
    {
        var since = DateTime.UtcNow.AddDays(-1);

        return await _context.Devices
            .Include(d => d.Records
                .Where(r => r.Room == room && r.Timestamp >= since)
                .OrderByDescending(r => r.Timestamp))
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == deviceId, ct);
    }
}