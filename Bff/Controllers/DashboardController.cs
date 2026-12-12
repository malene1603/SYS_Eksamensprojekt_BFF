using Bff.Application;
using Bff.Contracts.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bff.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "organiser")]
public class DashboardController(DashboardService dashboard, AttendeeService attendees) : ControllerBase
{
    [HttpGet("events")]
    public async Task<ActionResult<DashboardResponse>> GetEvents(CancellationToken ct)
    {
        var result = await dashboard.GetEventsAsync(ct);
        if (result is null) return StatusCode(StatusCodes.Status503ServiceUnavailable);

        Response.Headers["X-Cache"] = result.CacheHit ? "HIT" : "MISS";
        return Ok(result.Body);
    }

    [HttpGet("events/{id:int}/attendees")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetAttendees(int id, CancellationToken ct)
    {
        var result = await attendees.GetAsync(id, ct);
        if (result is null) return StatusCode(StatusCodes.Status503ServiceUnavailable);
        return Ok(result);
    }
}