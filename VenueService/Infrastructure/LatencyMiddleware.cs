using Microsoft.Extensions.Options;

namespace VenueService.Infrastructure;

public class FaultOptions
{
    public int DelayMs { get; set; } = 5;
}

public class LatencyMiddleware(RequestDelegate next, IOptions<FaultOptions> options)
{
    public async Task InvokeAsync(HttpContext context)
    {
        if(options.Value.DelayMs > 0)
            await Task.Delay(options.Value.DelayMs,  context.RequestAborted);
        
        await next(context);
    }
}