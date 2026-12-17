using Microsoft.Extensions.Options;

namespace VenueService.Infrastructure;

// Indeholder indstillinger for den simulerede forsinkelse.
public class FaultOptions
{
    public int DelayMs { get; set; } = 5;
}

// Tilføjer en forsinkelse på alle indgående requests.
public class LatencyMiddleware(RequestDelegate next, IOptions<FaultOptions> options)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Venter det antal millisekunder, der er angivet i indstillingerne.
        if (options.Value.DelayMs > 0)
            await Task.Delay(options.Value.DelayMs, context.RequestAborted);

        await next(context);
    }
}