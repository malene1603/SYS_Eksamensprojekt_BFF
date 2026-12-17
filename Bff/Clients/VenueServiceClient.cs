using System.Net.Http.Json;
using Bff.Contracts.Downstream;

namespace Bff.Clients;

// Står for kommunikationen med VenueService.
public class VenueServiceClient(HttpClient http)
{
    // Henter alle lokaler.
    public async Task<IReadOnlyList<VenueDto>> GetVenueAsync(CancellationToken ct) =>
        await http.GetFromJsonAsync<List<VenueDto>>("api/venues", ct) ?? [];
}