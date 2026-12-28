using IoTTelemetryLab.Contracts;
using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController(ITelemetryRepository repository) : ControllerBase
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
    public async Task<ActionResult<DeviceSummary>> Create(DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name)) return BadRequest("Назва пристрою не може бути порожньою.");
        if (await repository.DeviceNameExistsAsync(name, ct: ct)) return Conflict($"Пристрій '{name}' уже існує.");
        var device = await repository.AddDeviceAsync(name, ct);
        var response = new DeviceSummary(device.Id, device.Name, 0);
        return CreatedAtAction(nameof(GetById), new { id = device.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Rename(int id, DeviceNameRequest request, CancellationToken ct)
    {
        var name = request.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name)) return BadRequest("Назва пристрою не може бути порожньою.");
        if (await repository.DeviceNameExistsAsync(name, id, ct)) return Conflict($"Пристрій '{name}' уже існує.");
        if (!await repository.RenameDeviceAsync(id, name, ct)) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await repository.DeleteDeviceAsync(id, ct) ? NoContent() : NotFound();

    // Варіант 8, завдання Б: статистика пристроїв за напрямком вітру.
    [HttpGet("direction-stats")]
    public async Task<ActionResult<List<DeviceDirectionStat>>> GetDirectionStats(
        [FromQuery] string direction = "N", CancellationToken ct = default)
        => await repository.GetDeviceDirectionStatsAsync(direction, ct);
}
