using Bff.Clients;

namespace Bff.Application;

public class AttendeeService(EventServiceClient events, DownstreamCall calls)
{
    public async Task<IReadOnlyList<string>?> GetAsync(int eventId, CancellationToken ct)
    {
        var fetched = await calls.TryAsync(
            $"attendees-{eventId}", null, token => events.GetAttendeesAsync(eventId, token), 1000, ct);
        return fetched.Value;
    }
}