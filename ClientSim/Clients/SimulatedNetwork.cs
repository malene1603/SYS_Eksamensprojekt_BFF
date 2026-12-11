using System.Net.Http.Headers;
using System.Text;

namespace ClientSim.Clients;

public static class SimulatedNetwork
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };
    
    public static readonly string EventUrl = Environment.GetEnvironmentVariable("EVENT_URL") ?? "http://localhost:5001";
    public static readonly string VenueUrl = Environment.GetEnvironmentVariable("VENUE_URL") ?? "http://localhost:5002";
    public static readonly string BffUrl = Environment.GetEnvironmentVariable("BFF_URL") ?? "http://localhost:5050";
    
    // Simulerer mobilnet: vent netDelayMs (en RTT), og kald derefter. Returnerer null ved fejl eller timeout.
    public static async Task<string?> Get(string url, int netDelayMs, Counter bytes, int timeoutMs,
        string? token = null)
    {
        await Task.Delay(netDelayMs);
        using var cts = new CancellationTokenSource(timeoutMs);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            if (token is not null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            using var response = await Http.SendAsync(request, cts.Token);
            var body = await response.Content.ReadAsStringAsync(cts.Token);
            bytes.Add(Encoding.UTF8.GetByteCount(body));
            return response.IsSuccessStatusCode ? body : null;
        }
        catch (Exception e) when (e is HttpRequestException or OperationCanceledException)
        {
            return null;
        }
    }
}