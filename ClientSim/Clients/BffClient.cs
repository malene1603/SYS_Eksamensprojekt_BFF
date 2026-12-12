using System.Text.Json;

namespace ClientSim.Clients;

public static class BffClient
{
    public static async Task<Result> RunAsync(string client, Options o)
    {
        var bytes = new Counter();
        var path = client == "mobile" ? "/api/mobile/programme" : "/api/dashboard/events";
        var body = await SimulatedNetwork.Get(SimulatedNetwork.BffUrl + path, o.NetDelay, bytes, 10000, Token(client));
        if (body is null) return new Result(bytes.Value, false, false);

        using var document = JsonDocument.Parse(body);
        var partial = document.RootElement.GetProperty("partial").GetBoolean();
        return new Result(bytes.Value, true, partial);
    }

    private static readonly Lazy<string> AttendeeToken = new(() => TokenFactory.Create("attendee"));
    private static readonly Lazy<string> OrganiserToken = new(() => TokenFactory.Create("organiser"));
    private static string? Token(string client) => client == "mobile" ? AttendeeToken.Value : OrganiserToken.Value;
}