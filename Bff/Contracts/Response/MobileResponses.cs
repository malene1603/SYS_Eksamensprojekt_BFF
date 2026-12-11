namespace Bff.Contracts.Response;

public record MobileEventDto(
    int Id,
    string Title,
    DateTime StartsAt,
    string? VenueName);
    
public record MobileProgrammeResponse(
    bool Partial,
    IReadOnlyList<MobileEventDto> Events);