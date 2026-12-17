using System.Net.Http.Json;
using Bff.Contracts.Downstream;

namespace Bff.Clients;

// Står for kommunikationen med EventService.
public class EventServiceClient(HttpClient http)
{
    // Henter alle arrangementer.
    public async Task<IReadOnlyList<EventDto>> GetEventsAsync(CancellationToken ct) => 
        await http.GetFromJsonAsync<List<EventDto>>("api/events", ct) ?? [];

    // Henter antal tilmeldte for hvert arrangement.
    public async Task<IReadOnlyList<RegistrationCountDto>> GetRegistrationCountsAsync(CancellationToken ct) => 
        await http.GetFromJsonAsync<List<RegistrationCountDto>>("api/events/registrations", ct) ?? [];

    // Henter deltagerlisten for et bestemt arrangement.
    public async Task<IReadOnlyList<string>> GetAttendeesAsync(int eventId, CancellationToken ct) =>
        await http.GetFromJsonAsync<List<string>>($"api/events/{eventId}/attendees", ct) ?? [];
}