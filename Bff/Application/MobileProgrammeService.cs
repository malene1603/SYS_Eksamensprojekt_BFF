using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class MobileProgrammeService(EventServiceClient events, VenueServiceClient venues, DownstreamCall calls)
{
    private const int CoreTimeoutMs = 1000;
    private const int ExtraTimeoutMs = 500;
    private static readonly TimeSpan EventTtl = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan VenueTtl = TimeSpan.FromSeconds(60);

    public async Task<Aggregate<MobileProgrammeResponse>?> GetAsync(CancellationToken ct)
    {
        var eventsTask = calls.TryAsync("events", EventTtl, events.GetEventsAsync, CoreTimeoutMs, ct);
        var venuesTask = calls.TryAsync("venues", VenueTtl, venues.GetVenueAsync, ExtraTimeoutMs, ct);
        await Task.WhenAll(eventsTask, venuesTask);

        var eventList = eventsTask.Result.Value;
        if (eventList is null) return null;

        var venueById = venuesTask.Result.Value?.ToDictionary(v => v.Id);
        var items = eventList
            .Select(e => new MobileEventDto(e.Id, e.Title, e.StartsAt, venueById?.GetValueOrDefault(e.VenueId)?.Name))
            .ToList();

        var body = new MobileProgrammeResponse(venueById is null, items);
        return new Aggregate<MobileProgrammeResponse>(body, eventsTask.Result.FromCache && venuesTask.Result.FromCache);
    }
}