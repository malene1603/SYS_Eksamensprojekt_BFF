namespace VenueService.Domain;

public interface IVenueRepository
{
    IReadOnlyList<Venue> GetAll();
    bool UpdateCapacity(int id, int Capacity);
}