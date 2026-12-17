using System.Text.Json;

namespace ClientSim.Clients;

// Står for klientens kald til BFF'en.
public static class BffClient
{
    public static async Task<Result> RunAsync(string client, Options o)
    {
        var bytes = new Counter();

        // Vælger endpoint ud fra klienttypen.
        var path = client == "mobile" ? "/api/mobile/programme" : "/api/dashboard/events";

        // Sender request med simuleret netværksforsinkelse og det relevante token.
        var body = await SimulatedNetwork.Get(SimulatedNetwork.BffUrl + path, o.NetDelay, bytes, 10000, Token(client));
        if (body is null) return new Result(bytes.Value, false, false);

        // Kontrollerer, om BFF'en har returneret et delvist svar.
        using var document = JsonDocument.Parse(body);
        var partial = document.RootElement.GetProperty("partial").GetBoolean();
        return new Result(bytes.Value, true, partial);
    }

    // Opretter kun tokens én gang for hver brugerrolle.
    private static readonly Lazy<string> AttendeeToken = new(() => TokenFactory.Create("attendee"));
    private static readonly Lazy<string> OrganiserToken = new(() => TokenFactory.Create("organiser"));

    // Vælger token ud fra klienttypen.
    private static string? Token(string client) => client == "mobile" ? AttendeeToken.Value : OrganiserToken.Value;
}