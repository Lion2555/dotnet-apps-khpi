using IoTTelemetryLab.Models;

namespace IoTTelemetryLab.Data;

/// <summary>
/// Контракт асинхронного репозиторію для роботи з пристроями та показами телеметрії.
/// </summary>
public interface ITelemetryRepository
{
    Task<Device> AddDeviceAsync(string name, CancellationToken ct = default);
    Task AddReadingsAsync(int deviceId, IEnumerable<TelemetryRecord> readings, CancellationToken ct = default);

    Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default);
    Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default);
    Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default);

    Task<bool> RenameDeviceAsync(int id, string newName, CancellationToken ct = default);
    Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default);

    // Методи, додані для Web API (ЛР5)
    Task<bool> DeviceExistsAsync(int id, CancellationToken ct = default);
    Task<bool> DeviceNameExistsAsync(string name, int? exceptId = null, CancellationToken ct = default);
    Task<DeviceSummary?> GetSummaryAsync(int id, CancellationToken ct = default);
    Task<List<TelemetryRecord>> GetReadingsAsync(int deviceId, int take, CancellationToken ct = default);
    Task<TelemetryRecord?> GetReadingAsync(int deviceId, int readingId, CancellationToken ct = default);
    Task<TelemetryRecord> AddReadingAsync(int deviceId, double value, DateTime timestamp, string room, CancellationToken ct = default);

    // Варіант 7 — Завдання А: приміщення з показом вище порога, за алфавітом
    Task<List<string>> GetRoomsAboveThresholdAsync(double threshold = 20.0, CancellationToken ct = default);

    // Варіант 7 — Завдання Б: пристрій із показами вказаного приміщення за останню добу
    Task<Device?> GetDeviceWithRoomRecordsLastDayAsync(int deviceId, string room, CancellationToken ct = default);
}