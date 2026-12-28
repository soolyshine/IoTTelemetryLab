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

    public Task<int> CountRecordsAsync(int deviceId, CancellationToken ct = default) =>
        _context.Records.CountAsync(r => r.DeviceId == deviceId, ct);

    public Task<List<DeviceSummary>> GetSummariesAsync(CancellationToken ct = default) =>
        _context.Devices
            .AsNoTracking()
            .OrderBy(d => d.Id)
            .Select(d => new DeviceSummary(d.Id, d.Name, d.Records.Count))
            .ToListAsync(ct);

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
