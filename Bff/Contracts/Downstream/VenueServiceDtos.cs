namespace Bff.Contracts.Downstream;

public record VenueDto(
    int Id,
    string Name,
    string Address,
    int Capacity,
    string[] Equipment);