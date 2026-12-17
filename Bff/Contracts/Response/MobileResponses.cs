namespace Bff.Contracts.Response;

// Indeholder de oplysninger om et arrangement, der vises i mobilappen.
public record MobileEventDto(
    int Id,
    string Title,
    DateTime StartsAt,
    string? VenueName);

// Indeholder mobilprogrammets arrangementer og angiver, om nogle data mangler.
public record MobileProgrammeResponse(
    bool Partial,
    IReadOnlyList<MobileEventDto> Events);