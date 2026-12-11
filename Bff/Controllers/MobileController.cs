using Bff.Application;
using Bff.Contracts.Response;
using Microsoft.AspNetCore.Mvc;

namespace Bff.Controllers;

[ApiController]
[Route("api/mobile")]
public class MobileController(MobileProgrammeService service) : ControllerBase
{
    [HttpGet("programme")]
    public async Task<ActionResult<MobileProgrammeResponse>> GetProgramme(CancellationToken ct)
    {
        var response = await service.GetAsync(ct);
        if (response is null) return StatusCode(StatusCodes.Status503ServiceUnavailable);
        return Ok(response);
    }
}