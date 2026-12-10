namespace VenueService.Contracts;

public record VenueDto(
    int Id,
    string Name,
    string Address,
    int Capacity,
    string[] Equipment);