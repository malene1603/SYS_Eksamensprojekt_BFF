using System.Net.Http.Json;
using Bff.Contracts.Downstream;

namespace Bff.Clients;

public class EventServiceClient(HttpClient http)
{
    public async Task<IReadOnlyList<EventDto>> GetEventsAsync(CancellationToken ct) => 
        await http.GetFromJsonAsync<List<EventDto>>("api/events", ct) ?? [];
    
    public async Task<IReadOnlyList<RegistrationCountDto>> GetRegistrationCountsAsync(CancellationToken ct) => 
        await http.GetFromJsonAsync<List<RegistrationCountDto>>("api/events/registrations", ct) ?? [];
    
    public async Task<IReadOnlyList<string>> GetAttendeesAsync(int eventId, CancellationToken ct) =>
        await http.GetFromJsonAsync<List<string>>($"api/events/{eventId}/attendees", ct) ?? [];
}