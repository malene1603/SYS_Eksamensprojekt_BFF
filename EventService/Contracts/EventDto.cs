namespace EventService.Contracts;

// Indeholder de oplysninger, der sendes om et arrangement.
public record EventDto(
    int Id,
    string Title,
    DateTime StartsAt,
    DateTime EndsAt,
    int VenueId,
    string Speaker,
    string Description);