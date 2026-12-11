using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using static Bff.Tests.Support.BffTestHost;

namespace Bff.Tests;

public class ProgrammeTests
{
    [Fact]
    public async Task Mobile_aggregerer_events_og_lokaler()
    {
        var response = await Client(EventsOk, VenuesOk).GetAsync("/api/mobile/programme");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(json.GetProperty("partial").GetBoolean());
        Assert.Equal("Aula A", json.GetProperty("events")[0].GetProperty("venueName").GetString());
    }

    [Fact]
    public async Task Mobile_giver_partial_naar_lokale_servicen_timer_ud()
    {
        var response = await Client(EventsOk, Slow).GetAsync("/api/mobile/programme");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(json.GetProperty("partial").GetBoolean());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("events")[0].GetProperty("venueName").ValueKind);
    }

    [Fact]
    public async Task Mobile_giver_503_naar_events_er_nede()
    {
        var response = await Client(Failing, VenuesOk).GetAsync("/api/mobile/programme");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}