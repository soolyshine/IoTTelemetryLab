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
public class TelemetryController(
    ITelemetryRepository repository,
    IValidator<CreateReadingRequest> validator,
    ILogger<TelemetryController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ReadingResponse>>> GetAll(
        int deviceId,
        [Range(1, 500, ErrorMessage = "Параметр take має бути в межах від 1 до 500.")] int take = 50,
        CancellationToken ct = default)
    {
        if (!await repository.DeviceExistsAsync(deviceId, ct)) return NotFound();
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
    [Authorize(Policy = Policies.CanWriteReadings)]
    public async Task<ActionResult<ReadingResponse>> Create(int deviceId, CreateReadingRequest request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            validation.AddTo(ModelState);
            return ValidationProblem(ModelState);
        }

        if (!User.IsInRole(Roles.Admin) && !User.HasClaim("direction", request.Direction!))
        {
            logger.LogWarning("Користувач {UserName} не має доступу до напрямку {Direction}",
                User.Identity?.Name, request.Direction);
            return Forbid();
        }

        if (!await repository.DeviceExistsAsync(deviceId, ct)) return NotFound();
        var record = await repository.AddReadingAsync(
            deviceId, request.Value!.Value, request.Timestamp ?? DateTime.UtcNow, request.Direction!, ct);
        logger.LogInformation("Додано показ {ReadingId} пристрою {DeviceId} напрямку {Direction}",
            record.Id, deviceId, record.Direction);
        return CreatedAtAction(nameof(GetById), new { deviceId, readingId = record.Id }, ToResponse(record));
    }

    private static ReadingResponse ToResponse(TelemetryRecord r) =>
        new(r.Id, r.DeviceId, r.Value, r.Timestamp, r.Direction);
}
