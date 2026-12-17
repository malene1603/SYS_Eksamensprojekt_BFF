using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class DashboardService(EventServiceClient events, VenueServiceClient venues, DownstreamCall calls)
{
    // Timeout for de vigtigste data og ekstra data.
    private const int CoreTimeoutMs = 1000;
    private const int ExtraTimeoutMs = 500;
    
    // Hvor længe data gemmes i cachen.
    private static readonly TimeSpan EventTtl = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan VenueTtl = TimeSpan.FromSeconds(60);

    public async Task<Aggregate<DashboardResponse>?> GetEventsAsync(CancellationToken ct)
    {
        // Henter arrangementer, tilmeldinger og lokaler parallelt.
        var eventsTask = calls.TryAsync("events", EventTtl, events.GetEventsAsync, CoreTimeoutMs, ct);
        
        // Tilmeldinger ændrer sig ofte og gemmes derfor ikke i cachen.
        var registrationsTask = calls.TryAsync("registrations", null, events.GetRegistrationCountsAsync, ExtraTimeoutMs, ct);
        var venuesTask = calls.TryAsync("venues", VenueTtl, venues.GetVenueAsync, ExtraTimeoutMs, ct);
        await Task.WhenAll(eventsTask, registrationsTask, venuesTask);

        // Arrangementer er nødvendige for at kunne opbygge dashboardet.
        var eventList = eventsTask.Result.Value;
        if (eventList is null) return null;

        // Omdanner data til opslag, så de er nemmere at finde ud fra ID.
        var venueById = venuesTask.Result.Value?.ToDictionary(v => v.Id);
        var registeredById = registrationsTask.Result.Value?.ToDictionary(r => r.EventId, r => r.Registered);

        // Registrerer hvilke ekstra data der mangler.
        var missing = new List<string>();
        if (venueById is null) missing.Add("venue");
        if (registeredById is null) missing.Add("registrations");

        // Samler data til dashboardet for hvert arrangement.
        var items = eventList.Select(e =>
        {
            var venue = venueById?.GetValueOrDefault(e.VenueId);
            int? registered = registeredById?.GetValueOrDefault(e.Id);
            
            // Beregner, hvor stor en del af lokalets kapacitet der er fyldt.
            int? fillPercent = venue is not null && registered is not null && venue.Capacity > 0
                ? (int)Math.Round(registered.Value * 100.0 / venue.Capacity)
                : null;

            return new DashboardEventDto(
                e.Id, e.Title, e.StartsAt, e.EndsAt, e.Speaker,
                venue is null ? null : new DashboardVenueDto(venue.Name, venue.Address, venue.Capacity),
                registered,
                fillPercent);
        }).ToList();

        // Markerer svaret som delvist, hvis nogle af de ekstra data mangler.
        var body = new DashboardResponse(missing.Count > 0, missing, items);
        
        // CacheHit er kun true, hvis både arrangementer og lokaler kom fra cachen.
        return new Aggregate<DashboardResponse>(body, eventsTask.Result.FromCache && venuesTask.Result.FromCache);
    }
}