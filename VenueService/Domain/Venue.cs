namespace VenueService.Domain;

// Repræsenterer et lokale med adresse, kapacitet og tilgængeligt udstyr.
public record Venue(
    int Id,
    string Name,
    string Address,
    int Capacity,
    string[] Equipment);