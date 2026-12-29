using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using IoTTelemetryLab.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DevicesController(
    ITelemetryRepository repository,
    ILogger<DevicesController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DeviceSummary>>> GetAll(CancellationToken ct)
        => await repository.GetSummariesAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceSummary>> GetById(int id, CancellationToken ct)
    {
        var summary = await repository.GetSummaryAsync(id, ct);
        return summary is null ? NotFound() : summary;
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DeviceSummary>> Create(DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (await repository.DeviceNameExistsAsync(name, ct: ct))
        {
            logger.LogWarning("Спроба створити пристрій із наявною назвою {DeviceName}", name);
            return Problem(title: "Конфлікт даних", detail: $"Пристрій '{name}' уже існує.",
                statusCode: StatusCodes.Status409Conflict);
        }
        var device = await repository.AddDeviceAsync(name, ct);
        logger.LogInformation("Створено пристрій {DeviceId} з назвою {DeviceName}", device.Id, device.Name);
        return CreatedAtAction(nameof(GetById), new { id = device.Id }, new DeviceSummary(device.Id, device.Name, 0));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Rename(int id, DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name.Trim();
        if (await repository.DeviceNameExistsAsync(name, id, ct))
            return Problem(title: "Конфлікт даних", detail: $"Пристрій '{name}' уже існує.",
                statusCode: StatusCodes.Status409Conflict);
        if (!await repository.RenameDeviceAsync(id, name, ct)) return NotFound();
        logger.LogInformation("Пристрій {DeviceId} перейменовано на {DeviceName}", id, name);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        if (!await repository.DeleteDeviceAsync(id, ct)) return NotFound();
        logger.LogInformation("Видалено пристрій {DeviceId} разом з його показами", id);
        return NoContent();
    }

    [HttpGet("direction-stats")]
    public async Task<ActionResult<List<DeviceDirectionStat>>> GetDirectionStats(
        [FromQuery] string direction = "N", CancellationToken ct = default)
        => await repository.GetDeviceDirectionStatsAsync(direction, ct);
}
