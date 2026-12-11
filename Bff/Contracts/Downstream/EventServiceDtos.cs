namespace Bff.Contracts.Downstream;

public record EventDto(
    int Id,
    string Title,
    DateTime StartsAt,
    DateTime EndsAt,
    int VenueId,
    string Speaker,
    string Description);
    
public record RegistrationCountDto(
    int EventId,
    int Registered);