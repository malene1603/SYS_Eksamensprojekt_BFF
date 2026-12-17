using Bff.Clients;

namespace Bff.Application;

// Henter deltagerlisten for et arrangement.
public class AttendeeService(EventServiceClient events, DownstreamCall calls)
{
    public async Task<IReadOnlyList<string>?> GetAsync(int eventId, CancellationToken ct)
    {
        // Henter deltagerlisten med en timeout på 1000 ms.
        var fetched = await calls.TryAsync(
            $"attendees-{eventId}", null, token => events.GetAttendeesAsync(eventId, token), 1000, ct);
        return fetched.Value;
    }
}