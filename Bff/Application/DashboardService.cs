using Bff.Clients;
using Bff.Contracts.Response;

namespace Bff.Application;

public class DashboardService(EventServiceClient events, VenueServiceClient venues)
{
    private const int CoreTimeoutMs = 1000;
    private const int ExtraTimeoutMs = 500;

    // Returnerer null, hvis kernedata (events) ikke kunne hentes.
    public async Task<DashboardResponse?> GetEventsAsync(CancellationToken ct)
    {
        var eventsTask = DownstreamCall.TryAsync(events.GetEventsAsync, CoreTimeoutMs, ct);
        var registrationsTask = DownstreamCall.TryAsync(events.GetRegistrationCountsAsync, ExtraTimeoutMs, ct);
        var venuesTask = DownstreamCall.TryAsync(venues.GetVenueAsync, ExtraTimeoutMs, ct);
        await Task.WhenAll(eventsTask, registrationsTask, venuesTask);

        var eventList = eventsTask.Result;
        if (eventList is null) return null;

        var venueById = venuesTask.Result?.ToDictionary(v => v.Id);
        var registeredById = registrationsTask.Result?.ToDictionary(r => r.EventId, r => r.Registered);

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

        return new DashboardResponse(missing.Count > 0, missing, items);
    }
}