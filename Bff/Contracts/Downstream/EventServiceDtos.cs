namespace Bff.Contracts.Downstream;

// Indeholder de oplysninger om et arrangement, som hentes fra EventService.
public record EventDto(
    int Id,
    string Title,
    DateTime StartsAt,
    DateTime EndsAt,
    int VenueId,
    string Speaker,
    string Description);

// Indeholder antal tilmeldte til et arrangement.
public record RegistrationCountDto(
    int EventId,
    int Registered);