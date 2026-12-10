using VenueService.Domain;

namespace VenueService.Infrastructure;

public class InMemoryVenueRepository : IVenueRepository
{
    private readonly object _lock = new();
    
    private readonly List<Venue> _venues =
    [
        new(1, "Foredragssalen", "Hovedgaden 23", 120, ["Projektor", "Lydanlæg"]),
        new(2, "Mødelokale 1", "Hovedgaden 23", 30, ["Whiteboard"]),
        new(3, "Kantinen", "Storegade 14", 80, ["Lydanlæg"]),
        new(4, "Auditorium", "Storegade 14", 200, ["Projektor", "Lydanlæg", "Scene"])
    ];

    public IReadOnlyList<Venue> GetAll()
    {
        lock (_lock)
        {
            return _venues.ToList();
        }
    }

    public bool UpdateCapacity(int id, int capacity)
    {
        lock (_lock)
        {
            var index = _venues.FindIndex(v => v.Id == id);
            if (index < 0) return false;
            
            _venues[index] = _venues[index] with { Capacity = capacity };
            return true;
        }
    }
}