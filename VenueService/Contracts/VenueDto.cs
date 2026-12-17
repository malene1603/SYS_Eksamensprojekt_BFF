namespace VenueService.Contracts;

// Indeholder oplysninger om et lokale, herunder kapacitet og udstyr.
public record VenueDto(
    int Id,
    string Name,
    string Address,
    int Capacity,
    string[] Equipment);