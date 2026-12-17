namespace Bff.Contracts.Response;

// Indeholder de lokaleoplysninger, der vises i dashboardet.
public record DashboardVenueDto(
    string Name,
    string Address,
    int Capacity);

// Indeholder oplysninger om et arrangement i dashboardet.
public record DashboardEventDto(
    int Id,
    string Name,
    DateTime StartsAt,
    DateTime EndsAt,
    string Speaker,
    DashboardVenueDto? Venue,
    int? Registered,
    int? FillPercent);

// Indeholder dashboardets samlede svar og angiver, om nogle data mangler.
public record DashboardResponse(
    bool Partial,
    IReadOnlyList<string> Missing,
    IReadOnlyList<DashboardEventDto> Events);