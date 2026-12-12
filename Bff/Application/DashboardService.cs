using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class DashboardService(EventServiceClient events, VenueServiceClient venues, DownstreamCall calls)
{
    private const int CoreTimeoutMs = 1000;
    private const int ExtraTimeoutMs = 500;
    private static readonly TimeSpan EventTtl = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan VenueTtl = TimeSpan.FromSeconds(60);

    public async Task<Aggregate<DashboardResponse>?> GetEventsAsync(CancellationToken ct)
    {
        var eventsTask = calls.TryAsync("events", EventTtl, events.GetEventsAsync, CoreTimeoutMs, ct);
        // Registreringer ændrer sig ofte og caches derfor ikke (ttl = null)
        var registrationsTask = calls.TryAsync("registrations", null, events.GetRegistrationCountsAsync, ExtraTimeoutMs, ct);
        var venuesTask = calls.TryAsync("venues", VenueTtl, venues.GetVenueAsync, ExtraTimeoutMs, ct);
        await Task.WhenAll(eventsTask, registrationsTask, venuesTask);

        var eventList = eventsTask.Result.Value;
        if (eventList is null) return null;

        var venueById = venuesTask.Result.Value?.ToDictionary(v => v.Id);
        var registeredById = registrationsTask.Result.Value?.ToDictionary(r => r.EventId, r => r.Registered);

        var missing = new List<string>();
        if (venueById is null) missing.Add("venue");
        if (registeredById is null) missing.Add("registrations");

        var items = eventList.Select(e =>
        {
            var venue = venueById?.GetValueOrDefault(e.VenueId);
            int? registered = registeredById?.GetValueOrDefault(e.Id);
            int? fillPercent = venue is not null && registered is not null && venue.Capacity > 0
                ? (int)Math.Round(registered.Value * 100.0 / venue.Capacity)
                : null;

            return new DashboardEventDto(
                e.Id, e.Title, e.StartsAt, e.EndsAt, e.Speaker,
                venue is null ? null : new DashboardVenueDto(venue.Name, venue.Address, venue.Capacity),
                registered,
                fillPercent);
        }).ToList();

        var body = new DashboardResponse(missing.Count > 0, missing, items);
        return new Aggregate<DashboardResponse>(body, eventsTask.Result.FromCache && venuesTask.Result.FromCache);
    }
}