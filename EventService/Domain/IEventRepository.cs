namespace EventService.Domain;

public interface IEventRepository
{
    IReadOnlyList<Event> GetEvents();
    IReadOnlyList<Registration>  GetRegistrations();
}