using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/devices/{deviceId:int}/readings")]
public class TelemetryController(ITelemetryRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ReadingResponse>>> GetAll(int deviceId, int take = 50, CancellationToken ct = default)
    {
        if (!await repository.DeviceExistsAsync(deviceId, ct)) return NotFound();
        take = Math.Clamp(take, 1, 500);
        var records = await repository.GetReadingsAsync(deviceId, take, ct);
        return records.Select(ToResponse).ToList();
    }

    [HttpGet("{readingId:int}")]
    public async Task<ActionResult<ReadingResponse>> GetById(int deviceId, int readingId, CancellationToken ct)
    {
        var record = await repository.GetReadingAsync(deviceId, readingId, ct);
        return record is null ? NotFound() : ToResponse(record);
    }

    [HttpPost]
    public async Task<ActionResult<ReadingResponse>> Create(int deviceId, CreateReadingRequest request, CancellationToken ct)
    {
        if (!await repository.DeviceExistsAsync(deviceId, ct)) return NotFound();
        var record = await repository.AddReadingAsync(deviceId, request.Value, request.Timestamp ?? DateTime.UtcNow, ct);
        return CreatedAtAction(nameof(GetById), new { deviceId, readingId = record.Id }, ToResponse(record));
    }

    private static ReadingResponse ToResponse(TelemetryRecord r) => new(r.Id, r.DeviceId, r.Value, r.Timestamp);
}
