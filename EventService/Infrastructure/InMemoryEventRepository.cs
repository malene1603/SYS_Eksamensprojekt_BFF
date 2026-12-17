using EventService.Domain;

namespace EventService.Infrastructure;

// Indeholder testdata for arrangementer og tilmeldinger i hukommelsen.
public class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _events;
    private readonly List<Registration> _registrations;

    public InMemoryEventRepository()
    {
        // Bruger den samme beskrivelse til alle arrangementer.
        var description = string.Concat(Enumerable.Repeat("Lorem ipsum dolor sit amet.", 25));
        var day = DateTime.Today;

        // Opretter 24 arrangementer med forskellige tidspunkter og lokaler.
        _events = Enumerable.Range(1, 24)
            .Select(i => new Event(
                i, $"Session {i}", day.AddHours(8 + i), day.AddHours(9 + i),
                VenueId: (i % 4) + 1, Speaker: $"Taler {i}", Description: description))
            .ToList();

        // Opretter et antal tilmeldinger til hvert arrangement.
        _registrations = _events
            .SelectMany(e => Enumerable.Range(1, e.Id * 3 % 25)
                .Select(n => new Registration(e.Id, $"Deltager {e.Id}-{n}")))
            .ToList();
    }

    // Returnerer arrangementerne.
    public IReadOnlyList<Event> GetEvents() => _events;

    // Returnerer tilmeldingerne.
    public IReadOnlyList<Registration> GetRegistrations() => _registrations;
}