using EventService.Contracts;
using EventService.Domain;
using Microsoft.AspNetCore.Mvc;

namespace EventService.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IEventRepository repository) : ControllerBase
{
    // Henter alle arrangementer og mapper dem til EventDto.
    [HttpGet]
    public ActionResult<IEnumerable<EventDto>> GetAll() =>
        Ok(repository.GetEvents().Select(e =>
            new EventDto(e.Id, e.Title, e.StartsAt, e.EndsAt, e.VenueId, e.Speaker, e.Description)));

    // Henter tilmeldinger og tæller, hvor mange der er tilmeldt hvert arrangement.
    [HttpGet("registrations")]
    public ActionResult<IEnumerable<RegistrationCountDto>> GetRegistrationCounts() =>
        Ok(repository.GetRegistrations()
            .GroupBy(r => r.EventId)
            .Select(g => new RegistrationCountDto(g.Key, g.Count())));

    // Henter deltagerlisten for et bestemt arrangement.
    [HttpGet("{id:int}/attendees")]
    public ActionResult<IEnumerable<string>> GetAttendees(int id)
    {
        // Returnerer 404, hvis arrangementet ikke findes.
        if (repository.GetEvents().All(e => e.Id != id))
            return NotFound();

        return Ok(repository.GetRegistrations()
            .Where(r => r.EventId == id)
            .Select(r => r.AttendeeName));
    }
}