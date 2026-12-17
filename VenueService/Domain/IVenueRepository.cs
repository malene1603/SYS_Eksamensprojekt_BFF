namespace VenueService.Domain;

// Definerer metoderne til at hente lokaler og opdatere deres kapacitet.
public interface IVenueRepository
{
    IReadOnlyList<Venue> GetAll();
    bool UpdateCapacity(int id, int Capacity);
}