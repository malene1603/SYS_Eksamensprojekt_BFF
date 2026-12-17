using System.Text.Json;

namespace ClientSim.Clients;

// Direkte klientkald: klienten kalder selv services og samler data.
public static class DirectClient
{
    private const int CoreTimeoutMs = 1000;

    // Konverterer JSON til den ønskede datatype.
    private static T? Parse<T>(string? json) where T : class =>
        json is null ? null : JsonSerializer.Deserialize<T>(json, JsonSerializerOptions.Web);

    // Mobil: Henter arrangementer og lokaler med to kald.
    public static async Task<Result> MobileAsync(Options o, bool parallel)
    {
        var bytes = new Counter();
        string? eventsJson, venuesJson;

        // Udfører begge kald samtidig, hvis parallel er true.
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
            // Udfører kaldende efter hinanden.
            eventsJson = await SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events", o.NetDelay, bytes, CoreTimeoutMs);
            venuesJson = await SimulatedNetwork.Get(SimulatedNetwork.VenueUrl + "/api/venues", o.NetDelay, bytes, o.ClientTimeoutMs);
        }

        var parsedEvents = Parse<List<EventDto>>(eventsJson);
        if (parsedEvents is null) return new Result(bytes.Value, false, false);

        // Opretter et opslag, så lokaler hurtigt kan findes ud fra deres ID.
        var venueById = Parse<List<VenueDto>>(venuesJson)?.ToDictionary(v => v.Id);

        // Samler selv de oplysninger, som mobilklienten skal bruge.
        var view = parsedEvents.Select(e => new
        {
            e.Id, e.Title, e.StartsAt,
            VenueName = venueById?.GetValueOrDefault(e.VenueId)?.Name
        }).ToList();

        return new Result(bytes.Value, view.Count > 0, Partial: venueById is null);
    }

    // Dashboard: Henter arrangementer, tilmeldinger og lokaler med tre kald.
    public static async Task<Result> DashboardAsync(Options o, bool parallel)
    {
        var bytes = new Counter();
        string? eventsJson, registrationsJson, venuesJson;

        // Udfører alle tre kald samtidig, hvis parallel er true.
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
            // Udfører kaldende efter hinanden.
            eventsJson = await SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events", o.NetDelay, bytes, CoreTimeoutMs);
            registrationsJson = await SimulatedNetwork.Get(SimulatedNetwork.EventUrl + "/api/events/registrations", o.NetDelay, bytes, o.ClientTimeoutMs);
            venuesJson = await SimulatedNetwork.Get(SimulatedNetwork.VenueUrl + "/api/venues", o.NetDelay, bytes, o.ClientTimeoutMs);
        }

        var parsedEvents = Parse<List<EventDto>>(eventsJson);
        if (parsedEvents is null) return new Result(bytes.Value, false, false);

        // Opretter opslag til at finde tilmeldinger og lokaler ud fra deres ID.
        var registeredById = Parse<List<RegistrationCountDto>>(registrationsJson)?.ToDictionary(r => r.EventId, r => r.Registered);
        var venueById = Parse<List<VenueDto>>(venuesJson)?.ToDictionary(v => v.Id);

        // Samler de oplysninger, som dashboardet skal bruge.
        var view = parsedEvents.Select(e => new
        {
            e.Id, e.Title, e.StartsAt, e.EndsAt, e.Speaker,
            Venue = venueById?.GetValueOrDefault(e.VenueId),
            Registered = registeredById?.GetValueOrDefault(e.Id)
        }).ToList();

        return new Result(bytes.Value, view.Count > 0, Partial: registeredById is null || venueById is null);
    }
}