namespace Bff.Contracts.Response;

public record DashboardVenueDto(
    string Name,
    string Address,
    int Capacity);
    
public record DashboardEventDto(
    int Id,
    string Name,
    DateTime StartsAt,
    DateTime EndsAt,
    string Speaker,
    DashboardVenueDto? Venue,
    int? Registered,
    int? FillPercent);
    
public record DashboardResponse(
    bool Partial,
    IReadOnlyList<string> Missing,
    IReadOnlyList<DashboardEventDto> Events);