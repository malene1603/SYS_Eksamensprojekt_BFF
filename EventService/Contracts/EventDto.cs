namespace EventService.Contracts;

public record EventDto(
    int Id,
    string Title,
    DateTime StartsAt,
    DateTime EndsAt,
    int VenueId,
    string Speaker,
    string Description);