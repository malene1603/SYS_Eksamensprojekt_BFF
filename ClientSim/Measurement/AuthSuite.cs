using System.Net.Http.Headers;

namespace ClientSim.Measurement;

// Tester adgangskontrollen på BFF'ens endpoints og direkte adgang til EventService.
public static class AuthSuite
{
    private static readonly HttpClient Http = new();

    public static async Task Run()
    {
        // Opretter testtokens til de to brugerroller.
        var attendee = TokenFactory.Create("attendee");
        var organiser = TokenFactory.Create("organiser");
        var bff = SimulatedNetwork.BffUrl;

        // Tester adgang til mobil- og dashboardendpoints med forskellige tokens.
        await Check("BFF /api/mobile/programme uden token", bff + "/api/mobile/programme", null);
        await Check("BFF /api/mobile/programme med attendee-token", bff + "/api/mobile/programme", attendee);
        await Check("BFF /api/dashboard/events med attendee-token", bff + "/api/dashboard/events", attendee);
        await Check("BFF /api/dashboard/events med organiser-token", bff + "/api/dashboard/events", organiser);
        await Check("BFF /api/dashboard/events/1/attendees, attendee-token", bff + "/api/dashboard/events/1/attendees", attendee);
        await Check("BFF /api/dashboard/events/1/attendees, organiser-token", bff + "/api/dashboard/events/1/attendees", organiser);

        // Tester om deltagerlisten kan hentes direkte fra EventService uden token.
        await Check("Direkte EventService /api/events/1/attendees uden token", SimulatedNetwork.EventUrl + "/api/events/1/attendees", null);
    }

    // Sender et request og udskriver statuskoden eller en forbindelsesfejl.
    private static async Task Check(string label, string url, string? token)
    {
        string result;
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            // Tilføjer JWT-token, hvis det er angivet.
            if (token is not null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await Http.SendAsync(request);
            result = ((int)response.StatusCode).ToString();
        }
        catch (HttpRequestException)
        {
            result = "forbindelse afvist";
        }

        Console.WriteLine($"{label,-64} {result}");
    }
}