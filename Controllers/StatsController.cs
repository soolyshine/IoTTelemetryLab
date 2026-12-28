using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/stats")]
public class StatsController(ITelemetryRepository repository) : ControllerBase
{
    // Варіант 8, завдання А.
    [HttpGet("directions")]
    public async Task<ActionResult<List<DirectionStat>>> GetDirections(CancellationToken ct)
        => await repository.GetDirectionStatsAsync(ct);
}
