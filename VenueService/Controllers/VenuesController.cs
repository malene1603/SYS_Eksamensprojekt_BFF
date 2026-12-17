using Microsoft.AspNetCore.Mvc;
using VenueService.Contracts;
using VenueService.Domain;

namespace VenueService.Controllers;

[ApiController]
[Route("api/venues")]
public class VenuesController(IVenueRepository repository) : ControllerBase
{
    // Henter alle lokaler og mapper dem til VenueDto.
    [HttpGet]
    public ActionResult<IEnumerable<VenueDto>> GetAll() =>
        Ok(repository.GetAll().Select(v =>
            new VenueDto(v.Id, v.Name, v.Address, v.Capacity, v.Equipment)));

    // Opdaterer kapaciteten for et lokale.
    [HttpPut("{id:int}/capacity")]
    public IActionResult UpdateCapacity(int id, UpdateCapacityRequest request) =>
        repository.UpdateCapacity(id, request.Capacity) ? NoContent() : NotFound();
}