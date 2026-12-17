using Microsoft.Extensions.Caching.Memory;

namespace Bff.Clients;

// Indeholder data fra et servicekald og information om, hvorvidt de kom fra cachen.
public record Fetched<T>(T? Value, bool FromCache) where T : class;

public class DownstreamCall(IMemoryCache cache, IConfiguration configuration)
{
    // Caching kan slås til og fra via miljøvariablen CACHE_ENABLED.
    private readonly bool _cacheEnabled = configuration.GetValue("CACHE_ENABLED", true);

    public async Task<Fetched<T>> TryAsync<T>(
        string cacheKey, TimeSpan? ttl, Func<CancellationToken, Task<T>> call, int timeoutMs, CancellationToken ct)
        where T : class
    {
        // Bruger kun cachen, hvis caching er slået til, og der er angivet en udløbstid.
        var useCache = ttl is not null && _cacheEnabled;

        // Returnerer data fra cachen, hvis de allerede findes.
        if (useCache && cache.TryGetValue(cacheKey, out T? cached) && cached is not null)
            return new Fetched<T>(cached, true);

        // Opretter en timeout for servicekaldet.
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeoutMs);

        try
        {
            // Kalder servicen og gemmer resultatet i cachen, hvis caching er slået til.
            var value = await call(cts.Token);
            if (useCache) cache.Set(cacheKey, value, ttl!.Value);

            return new Fetched<T>(value, false);
        }
        catch (Exception e) when (e is OperationCanceledException or HttpRequestException)
        {
            // Returnerer null, hvis kaldet får timeout eller servicen ikke kan kontaktes.
            return new Fetched<T>(null, false);
        }
    }
}