namespace Bff.Contracts.Downstream;

// Indeholder oplysninger om et lokale, som hentes fra VenueService.
public record VenueDto(
    int Id,
    string Name,
    string Address,
    int Capacity,
    string[] Equipment);