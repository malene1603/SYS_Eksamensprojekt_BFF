using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class MobileProgrammeService(EventServiceClient events, VenueServiceClient venues)
{
    public async Task<MobileProgrammeResponse> GetAsync(CancellationToken ct)
    {
        var eventsTask = events.GetEventsAsync(ct);
        var venuesTask = venues.GetVenueAsync(ct);
        await Task.WhenAll(eventsTask, venuesTask);

        var venueById = venuesTask.Result.ToDictionary(v => v.Id);
        var items = eventsTask.Result.Select(e =>
            new MobileEventDto(e.Id, e.Title, e.StartsAt, venueById.GetValueOrDefault(e.VenueId)?.Name)).ToList();
        
        return new MobileProgrammeResponse(false, items);
    }
}