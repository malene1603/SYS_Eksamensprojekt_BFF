namespace EventService.Domain;

// Definerer metoderne til at hente arrangementer og tilmeldinger.
public interface IEventRepository
{
    IReadOnlyList<Event> GetEvents();
    IReadOnlyList<Registration> GetRegistrations();
}