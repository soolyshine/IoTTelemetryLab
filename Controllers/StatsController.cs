using IoTTelemetryLab.Data;
using IoTTelemetryLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IoTTelemetryLab.Controllers;

[ApiController]
[Route("api/stats")]
[Authorize]
public class StatsController(ITelemetryRepository repository) : ControllerBase
{
    // Варіант 8, завдання А.
    [HttpGet("directions")]
    public async Task<ActionResult<List<DirectionStat>>> GetDirections(CancellationToken ct)
        => await repository.GetDirectionStatsAsync(ct);
}
