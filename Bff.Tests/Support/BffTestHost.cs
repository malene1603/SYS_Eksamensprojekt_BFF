using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Bff.Clients;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Handler = System.Func<System.Net.Http.HttpRequestMessage, System.Threading.CancellationToken, System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage>>;

namespace Bff.Tests.Support;

// Starter BFF'en i hukommelsen med falske services. Bruges af alle tests.
public static class BffTestHost
{
    // Testnøgle, der bruges til at oprette og kontrollere JWT-tokens.
    private const string Key = "test-key-test-key-test-key-test-key-1234";

    static BffTestHost() => Environment.SetEnvironmentVariable("JWT_KEY", Key);

    // Opretter et JSON-svar med statuskode 200.
    private static HttpResponseMessage Json(object body) =>
        new(HttpStatusCode.OK) { Content = JsonContent.Create(body) };

    // Testdata til arrangementer, lokaler og tilmeldinger.
    private static readonly object[] Events =
    [
        new { id = 1, title = "Session 1", startsAt = DateTime.UtcNow, endsAt = DateTime.UtcNow, venueId = 1, speaker = "S", description = "d" }
    ];

    private static readonly object[] Venues =
    [
        new { id = 1, name = "Aula A", address = "Vej 1", capacity = 100, equipment = Array.Empty<string>() }
    ];

    private static readonly object[] Registrations = [new { eventId = 1, registered = 10 }];

    // Falske services, der bruges i testene i stedet for de rigtige services.
    public static readonly Handler EventsOk = (request, _) =>
        Task.FromResult(Json(request.RequestUri!.AbsolutePath.EndsWith("/registrations") ? Registrations : Events));

    public static readonly Handler VenuesOk = (_, _) => Task.FromResult(Json(Venues));

    // Simulerer en service, der svarer med en fejl.
    public static readonly Handler Failing = (_, _) =>
        Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError));

    // Simulerer en langsom service, der først svarer efter fem sekunder.
    public static readonly Handler Slow = async (_, ct) =>
    {
        await Task.Delay(5000, ct);
        return Json(Venues);
    };

    // Opretter et JWT-token med den angivne brugerrolle.
    public static string Token(string role) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Issuer = "event-bff",
        Audience = "event-bff",
        Subject = new ClaimsIdentity([new Claim("sub", "test"), new Claim("role", role)]),
        Expires = DateTime.UtcNow.AddMinutes(10),
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key)), SecurityAlgorithms.HmacSha256)
    });

    // Starter BFF'en med de valgte falske services og opretter en testklient.
    public static HttpClient Client(Handler events, Handler venues, string? role = "attendee")
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
            {
                services.AddHttpClient<EventServiceClient>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FakeHandler(events));
                services.AddHttpClient<VenueServiceClient>()
                    .ConfigurePrimaryHttpMessageHandler(() => new FakeHandler(venues));
            }));

        var client = factory.CreateClient();

        // Tilføjer et token, hvis testen skal udføres med en bestemt brugerrolle.
        if (role is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token(role));

        return client;
    }
}