namespace ClientSim.Models;

// Indeholder oplysninger om et arrangement.
public record EventDto(
    int Id, 
    string Title, 
    DateTime StartsAt, 
    DateTime EndsAt, 
    int VenueId, 
    string Speaker, 
    string Description);

// Indeholder oplysninger om et lokale.
public record VenueDto(
    int Id, 
    string Name, 
    string Address, 
    int Capacity, 
    string[] Equipment);

// Indeholder antallet af tilmeldte til et arrangement.
public record RegistrationCountDto(
    int EventId, 
    int Registered);