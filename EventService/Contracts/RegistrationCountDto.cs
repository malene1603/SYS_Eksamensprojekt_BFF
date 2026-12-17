namespace EventService.Contracts;

// Indeholder antallet af tilmeldte til et arrangement.
public record RegistrationCountDto(int EventId, int Registered);