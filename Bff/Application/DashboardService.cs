using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class DashboardService(EventServiceClient events, VenueServiceClient venues)
{
    public async Task<DashboardResponse> GetEventsAsync(CancellationToken ct)
    {
        var eventsTask = events.GetEventsAsync(ct);
        var registrationsTask = events.GetRegistrationCountsAsync(ct);
        var venuesTask = venues.GetVenueAsync(ct);
        await Task.WhenAll(eventsTask, registrationsTask, venuesTask);

        var venueById = venuesTask.Result.ToDictionary(v => v.Id);
        var registeredById = registrationsTask.Result.ToDictionary(r => r.EventId, r => r.Registered);

        var items = eventsTask.Result.Select(e =>
        {
            var venue = venueById[e.VenueId];
            var registered = registeredById.GetValueOrDefault(e.Id);
            return new DashboardEventDto(
                e.Id, e.Title, e.StartsAt, e.EndsAt, e.Speaker,
                new DashboardVenueDto(venue.Name, venue.Address, venue.Capacity), registered,
                (int)Math.Round(registered * 100.0 / venue.Capacity));
        }).ToList();
        
        return new DashboardResponse(false, [], items);
    }
}