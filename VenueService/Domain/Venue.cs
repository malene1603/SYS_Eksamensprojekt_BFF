namespace VenueService.Domain;

public record Venue(
    int Id,
    string Name,
    string Address,
    int Capacity,
    string[] Equipment);