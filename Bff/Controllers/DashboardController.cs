using Bff.Application;
using Bff.Contracts.Response;
using Microsoft.AspNetCore.Mvc;

namespace Bff.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet("events")]
    public async Task<ActionResult<DashboardResponse>> GetEvents(CancellationToken ct)
    {
        var response = await service.GetEventsAsync(ct);
        if (response is null) return StatusCode(StatusCodes.Status503ServiceUnavailable);
        return Ok(response);
    }
}