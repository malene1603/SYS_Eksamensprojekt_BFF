using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class MobileProgrammeService(EventServiceClient events, VenueServiceClient venues)
{
    private const int CoreTimeoutMs = 1000;
    private const int ExtraTimeoutMs = 500;
    
    public async Task<MobileProgrammeResponse?> GetAsync(CancellationToken ct)
    {
        var eventsTask = DownstreamCall.TryAsync(events.GetEventsAsync, CoreTimeoutMs, ct);
        var venuesTask = DownstreamCall.TryAsync(venues.GetVenueAsync, ExtraTimeoutMs, ct);
        await Task.WhenAll(eventsTask, venuesTask);

        var eventList = eventsTask.Result;
        if (eventList is null) return null;

        var venueById = venuesTask.Result?.ToDictionary(v => v.Id);
        var items = eventList
            .Select(e => new MobileEventDto(e.Id, e.Title, e.StartsAt, venueById?.GetValueOrDefault(e.VenueId)?.Name))
            .ToList();

        return new MobileProgrammeResponse(venueById is null, items);
    }
}