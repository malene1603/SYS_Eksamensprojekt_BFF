using System.Net.Http.Json;
using Bff.Contracts.Downstream;

namespace Bff.Clients;

public class VenueServiceClient(HttpClient http)
{
    public async Task<IReadOnlyList<VenueDto>> GetVenueAsync(CancellationToken ct) =>
    await http.GetFromJsonAsync<List<VenueDto>>("api/venues", ct) ?? [];
}