using VenueService.Domain;

namespace VenueService.Infrastructure;

// Indeholder testdata for lokaler og håndterer ændringer af deres kapacitet.
public class InMemoryVenueRepository : IVenueRepository
{
    private readonly object _lock = new();

    // Opretter fire lokaler med forskellige kapaciteter og udstyr.
    private readonly List<Venue> _venues =
    [
        new(1, "Foredragssalen", "Hovedgaden 23", 120, ["Projektor", "Lydanlæg"]),
        new(2, "Mødelokale 1", "Hovedgaden 23", 30, ["Whiteboard"]),
        new(3, "Kantinen", "Storegade 14", 80, ["Lydanlæg"]),
        new(4, "Auditorium", "Storegade 14", 200, ["Projektor", "Lydanlæg", "Scene"])
    ];

    public IReadOnlyList<Venue> GetAll()
    {
        // Sikrer, at listen ikke ændres, mens der hentes data.
        lock (_lock)
        {
            return _venues.ToList();
        }
    }

    public bool UpdateCapacity(int id, int capacity)
    {
        // Sikrer, at opdateringen ikke sker samtidig med en anden ændring.
        lock (_lock)
        {
            var index = _venues.FindIndex(v => v.Id == id);
            if (index < 0) return false;

            _venues[index] = _venues[index] with { Capacity = capacity };
            return true;
        }
    }
}