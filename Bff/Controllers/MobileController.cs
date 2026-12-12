using Bff.Application;
using Bff.Contracts.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bff.Controllers;

[ApiController]
[Route("api/mobile")]
[Authorize]
public class MobileController(MobileProgrammeService service) : ControllerBase
{
    [HttpGet("programme")]
    public async Task<ActionResult<MobileProgrammeResponse>> GetProgramme(CancellationToken ct)
    {
        var result = await service.GetAsync(ct);
        if (result is null) return StatusCode(StatusCodes.Status503ServiceUnavailable);

        Response.Headers["X-Cache"] = result.CacheHit ? "HIT" : "MISS";
        return Ok(result.Body);
    }
}