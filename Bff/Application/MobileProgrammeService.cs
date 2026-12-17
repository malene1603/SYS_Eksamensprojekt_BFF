using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class MobileProgrammeService(EventServiceClient events, VenueServiceClient venues, DownstreamCall calls)
{
    // Timeout for arrangementer og ekstra data.
    private const int CoreTimeoutMs = 1000;
    private const int ExtraTimeoutMs = 500;
    
    // Hvor længe data gemmes i cachen.
    private static readonly TimeSpan EventTtl = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan VenueTtl = TimeSpan.FromSeconds(60);

    public async Task<Aggregate<MobileProgrammeResponse>?> GetAsync(CancellationToken ct)
    {
        // Henter arrangementer og lokaler parallelt.
        var eventsTask = calls.TryAsync("events", EventTtl, events.GetEventsAsync, CoreTimeoutMs, ct);
        var venuesTask = calls.TryAsync("venues", VenueTtl, venues.GetVenueAsync, ExtraTimeoutMs, ct);
        await Task.WhenAll(eventsTask, venuesTask);

        // Arrangementer er nødvendige for at kunne vise programmet.
        var eventList = eventsTask.Result.Value;
        if (eventList is null) return null;

        // Omdanner lokalerne til opslag, så de kan findes ud fra deres ID.
        var venueById = venuesTask.Result.Value?.ToDictionary(v => v.Id);
        
        // Samler de oplysninger, som mobilappen har brug for.
        var items = eventList
            .Select(e => new MobileEventDto(e.Id, e.Title, e.StartsAt, venueById?.GetValueOrDefault(e.VenueId)?.Name))
            .ToList();

        // Markerer svaret som delvist, hvis lokalerne ikke kunne hentes.
        var body = new MobileProgrammeResponse(venueById is null, items);
        
        // CacheHit er kun true, hvis både arrangementer og lokaler kom fra cachen.
        return new Aggregate<MobileProgrammeResponse>(body, eventsTask.Result.FromCache && venuesTask.Result.FromCache);
    }
}