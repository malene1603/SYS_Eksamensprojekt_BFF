using Microsoft.Extensions.Caching.Memory;

namespace Bff.Clients;

public record Fetched<T>(T? Value, bool FromCache) where T : class;

public class DownstreamCall(IMemoryCache cache, IConfiguration configuration)
{
    private readonly bool _cacheEnabled = configuration.GetValue("CACHE_ENABLED", true);

    public async Task<Fetched<T>> TryAsync<T>(
        string cacheKey, TimeSpan? ttl, Func<CancellationToken, Task<T>> call, int timeoutMs, CancellationToken ct)
        where T : class
    {
        var useCache = ttl is not null && _cacheEnabled;
        if (useCache && cache.TryGetValue(cacheKey, out T? cached) && cached is not null)
            return new Fetched<T>(cached, true);

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeoutMs);
        try
        {
            var value = await call(cts.Token);
            if (useCache) cache.Set(cacheKey, value, ttl!.Value);
            return new Fetched<T>(value, false);
        }
        catch (Exception e) when (e is OperationCanceledException or HttpRequestException)
        {
            return new Fetched<T>(null, false);
        }
    }
}