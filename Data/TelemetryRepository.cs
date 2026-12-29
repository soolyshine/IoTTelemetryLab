using IoTTelemetryLab.Models;
using Microsoft.EntityFrameworkCore;

namespace IoTTelemetryLab.Data;

public sealed class TelemetryRepository : ITelemetryRepository
{
    private readonly AppDbContext _context;

    public TelemetryRepository(AppDbContext context) => _context = context;

    public async Task<Device> AddDeviceAsync(string name, CancellationToken ct = default)
    {
        var device = new Device { Name = name };
        await _context.Devices.AddAsync(device, ct);
        await _context.SaveChangesAsync(ct);
        return device;
    }

    public async Task AddReadingsAsync(
        int deviceId, IEnumerable<TelemetryRecord> readings, CancellationToken ct = default)
    {
        var list = readings.ToList();
        foreach (var reading in list)
            reading.DeviceId = deviceId;

        await _context.Records.AddRangeAsync(list, ct);
        await _context.SaveChangesAsync(ct);
    }

    public Task<List<Device>> GetAllDevicesAsync(CancellationToken ct = default) =>
        _context.Devices
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .ToListAsync(ct);

    public Task<Device?> GetDeviceWithRecordsAsync(int id, CancellationToken ct = default) =>
        _context.Devices
            .Include(d => d.Records)
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default) =>
        _context.Devices
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .ToListAsync(ct);

    public Task<bool> DeviceExistsAsync(int id, CancellationToken ct = default) =>
        _context.Devices.AnyAsync(d => d.Id == id, ct);

    public async Task<bool> DeviceNameExistsAsync(string name, int? exceptId = null, CancellationToken ct = default)
    {
        var query = _context.Devices.Where(d => d.Name == name);
        if (exceptId is not null) query = query.Where(d => d.Id != exceptId.Value);
        return await query.AnyAsync(ct);
    }

    public Task<DeviceSummary?> GetSummaryAsync(int id, CancellationToken ct = default) =>
        _context.Devices.AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .FirstOrDefaultAsync(ct);

    public Task<List<TelemetryRecord>> GetReadingsAsync(int deviceId, int take, CancellationToken ct = default) =>
        _context.Records.AsNoTracking()
            .Where(r => r.DeviceId == deviceId)
            .OrderByDescending(r => r.Timestamp)
            .Take(take)
            .ToListAsync(ct);

    public Task<TelemetryRecord?> GetReadingAsync(int deviceId, int readingId, CancellationToken ct = default) =>
        _context.Records.AsNoTracking()
            .FirstOrDefaultAsync(r => r.DeviceId == deviceId && r.Id == readingId, ct);

    public async Task<TelemetryRecord> AddReadingAsync(int deviceId, double value, DateTime timestamp, string direction, CancellationToken ct = default)
    {
        var record = new TelemetryRecord { DeviceId = deviceId, Value = value, Timestamp = timestamp, Direction = direction };
        _context.Records.Add(record);
        await _context.SaveChangesAsync(ct);
        return record;
    }

    public async Task<bool> RenameDeviceAsync(
        int id, string newName, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null)
            return false;

        device.Name = newName;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteDeviceAsync(int id, CancellationToken ct = default)
    {
        var device = await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, ct);
        if (device is null)
            return false;

        _context.Devices.Remove(device);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    // Завдання А: асинхронна статистика за напрямками вітру.
    public async Task<List<DirectionStat>> GetDirectionStatsAsync(
        CancellationToken ct = default)
    {
        // Спочатку виконуємо агрегування на стороні БД у форматі,
        // який стабільно перекладається провайдером SQLite.
        var rows = await _context.Records
            .AsNoTracking()
            .GroupBy(r => r.Direction)
            .Select(g => new
            {
                Direction = g.Key,
                Count = g.Count(),
                AverageSpeed = g.Average(r => r.Value)
            })
            .OrderByDescending(x => x.AverageSpeed)
            .ToListAsync(ct);

        // Перетворення результату на record відбувається вже після SQL-запиту.
        return rows
            .Select(x => new DirectionStat(
                x.Direction,
                x.Count,
                x.AverageSpeed))
            .ToList();
    }

    // Завдання Б: один SQL-запит, що повертає кожен пристрій,
    // кількість показів заданого напрямку та середню швидкість.
    // Nullable Average повертає null, якщо для пристрою таких показів немає.
    public Task<List<DeviceDirectionStat>> GetDeviceDirectionStatsAsync(
        string direction, CancellationToken ct = default) =>
        _context.Devices
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .Select(d => new DeviceDirectionStat(
                d.Id,
                d.Name,
                d.Records.Count(r => r.Direction == direction),
                d.Records
                    .Where(r => r.Direction == direction)
                    .Select(r => (double?)r.Value)
                    .Average()))
            .ToListAsync(ct);
}
