using EventService.Contracts;
using EventService.Domain;
using Microsoft.AspNetCore.Mvc;

namespace EventService.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IEventRepository repository) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<EventDto>> GetAll() =>
        Ok(repository.GetEvents().Select(e =>
            new EventDto(e.Id, e.Title, e.StartsAt, e.EndsAt, e.VenueId, e.Speaker, e.Description)));

    [HttpGet("registrations")]
    public ActionResult<IEnumerable<RegistrationCountDto>> GetRegistrationCounts() =>
        Ok(repository.GetRegistrations()
            .GroupBy(r => r.EventId)
            .Select(g => new RegistrationCountDto(g.Key, g.Count())));

    [HttpGet("{id:int}/attendees")]
    public ActionResult<IEnumerable<string>> GetAttendees(int id)
    {
        if (repository.GetEvents().All(e => e.Id != id))
            return NotFound();

        return Ok(repository.GetRegistrations()
            .Where(r => r.EventId == id)
            .Select(r => r.AttendeeName));
    }
}