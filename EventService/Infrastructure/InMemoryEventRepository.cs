using EventService.Domain;

namespace EventService.Infrastructure;

public class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _events;
    private readonly List<Registration> _registrations;

    public InMemoryEventRepository()
    {
        var description = string.Concat(Enumerable.Repeat("Lorem ipsum dolor sit amet.", 25));
        var day = DateTime.Today;
        
        _events = Enumerable.Range(1, 24)
            .Select(i => new Event(
                i, $"Session {i}", day.AddHours(8 + i), day.AddHours(9 + i),
                VenueId: (i % 4) + 1, Speaker: $"Taler {i}", Description: description))
            .ToList();
        
        _registrations = _events
            .SelectMany(e => Enumerable.Range(1, e.Id * 3 % 25)
                .Select(n => new Registration(e.Id, $"Deltager {e.Id}-{n}")))
            .ToList();
    }
    
    public IReadOnlyList<Event> GetEvents() => _events;
    public IReadOnlyList<Registration> GetRegistrations() => _registrations;
}