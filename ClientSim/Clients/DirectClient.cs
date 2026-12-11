using System.Text.Json;

namespace ClientSim.Clients;

// Direkte klientkald: klienten kender begge services, kalder dem selv og samler data selv.
public static class DirectClient
{
    private const int CoreTimeoutMs = 1000;

    private static T? Parse<T>(string? json) where T : class =>
        json is null ? null : JsonSerializer.Deserialize<T>(json, JsonSerializerOptions.Web);

    // Mobil: 2 kald (events + venues)
    public static async Task<Result> MobileAsync(Options o, bool parallel)
    {
        var bytes = new Counter();
        string? eventsJson, venuesJson;

        if (parallel)
        {
            var events = SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events", o.NetDelay, bytes, CoreTimeoutMs);
            var venues = SimulatedNetwork.Get(SimulatedNetwork.VenueUrl + "/api/venues", o.NetDelay, bytes, o.ClientTimeoutMs);
            await Task.WhenAll(events, venues);
            eventsJson = events.Result;
            venuesJson = venues.Result;
        }
        else
        {
            eventsJson = await SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events", o.NetDelay, bytes, CoreTimeoutMs);
            venuesJson = await SimulatedNetwork.Get(SimulatedNetwork.VenueUrl + "/api/venues", o.NetDelay, bytes, o.ClientTimeoutMs);
        }

        var parsedEvents = Parse<List<EventDto>>(eventsJson);
        if (parsedEvents is null) return new Result(bytes.Value, false, false);
        var venueById = Parse<List<VenueDto>>(venuesJson)?.ToDictionary(v => v.Id);

        // Klienten samler selv data (det arbejde, en BFF ellers ville gøre)
        var view = parsedEvents.Select(e => new
        {
            e.Id, e.Title, e.StartsAt,
            VenueName = venueById?.GetValueOrDefault(e.VenueId)?.Name
        }).ToList();

        return new Result(bytes.Value, view.Count > 0, Partial: venueById is null);
    }

    // Dashboard: 3 kald (events + registreringer + venues)
    public static async Task<Result> DashboardAsync(Options o, bool parallel)
    {
        var bytes = new Counter();
        string? eventsJson, registrationsJson, venuesJson;

        if (parallel)
        {
            var events = SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events", o.NetDelay, bytes, CoreTimeoutMs);
            var registrations = SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events/registrations", o.NetDelay, bytes, o.ClientTimeoutMs);
            var venues = SimulatedNetwork.Get(SimulatedNetwork.VenueUrl + "/api/venues", o.NetDelay, bytes, o.ClientTimeoutMs);
            await Task.WhenAll(events, registrations, venues);
            eventsJson = events.Result;
            registrationsJson = registrations.Result;
            venuesJson = venues.Result;
        }
        else
        {
            eventsJson = await SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events", o.NetDelay, bytes, CoreTimeoutMs);
            registrationsJson = await SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events/registrations", o.NetDelay, bytes, o.ClientTimeoutMs);
            venuesJson = await SimulatedNetwork.Get(SimulatedNetwork.VenueUrl + "/api/venues", o.NetDelay, bytes, o.ClientTimeoutMs);
        }

        var parsedEvents = Parse<List<EventDto>>(eventsJson);
        if (parsedEvents is null) return new Result(bytes.Value, false, false);
        var registeredById = Parse<List<RegistrationCountDto>>(registrationsJson)?.ToDictionary(r => r.EventId, r => r.Registered);
        var venueById = Parse<List<VenueDto>>(venuesJson)?.ToDictionary(v => v.Id);

        var view = parsedEvents.Select(e => new
        {
            e.Id, e.Title, e.StartsAt, e.EndsAt, e.Speaker,
            Venue = venueById?.GetValueOrDefault(e.VenueId),
            Registered = registeredById?.GetValueOrDefault(e.Id)
        }).ToList();

        return new Result(bytes.Value, view.Count > 0, Partial: registeredById is null || venueById is null);
    }
}