namespace Bff.Clients;

public static class DownstreamCall
{
    public static async Task<T?> TryAsync<T>(Func<CancellationToken, Task<T>> call, int timeoutMs, CancellationToken ct)
        where T : class
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeoutMs);
        try
        {
            return await call(cts.Token);
        }
        catch (Exception e) when (e is OperationCanceledException or HttpRequestException)
        {
            return null;
        }
    }
}