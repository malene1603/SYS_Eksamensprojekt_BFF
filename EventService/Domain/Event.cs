namespace EventService.Domain;

// Repræsenterer et arrangement med tidspunkt, lokale og beskrivelse.
public record Event(
    int Id,
    string Title,
    DateTime StartsAt,
    DateTime EndsAt,
    int VenueId,
    string Speaker,
    string Description);