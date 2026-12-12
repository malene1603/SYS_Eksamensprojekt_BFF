using System.Net;
using static Bff.Tests.Support.BffTestHost;

namespace Bff.Tests;

public class AuthTests
{
    [Fact]
    public async Task Mobil_uden_token_giver_401()
    {
        var response = await Client(EventsOk, VenuesOk, role: null).GetAsync("/api/mobile/programme");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Attendee_paa_dashboard_giver_403()
    {
        var response = await Client(EventsOk, VenuesOk, role: "attendee").GetAsync("/api/dashboard/events");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Organiser_paa_dashboard_giver_200()
    {
        var response = await Client(EventsOk, VenuesOk, role: "organiser").GetAsync("/api/dashboard/events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Attendee_paa_attendees_giver_403()
    {
        var response = await Client(EventsOk, VenuesOk, role: "attendee").GetAsync("/api/dashboard/events/1/attendees");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}