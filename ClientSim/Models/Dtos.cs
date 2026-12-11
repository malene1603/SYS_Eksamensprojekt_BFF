namespace ClientSim.Models;

public record EventDto(
    int Id, 
    string Title, 
    DateTime StartsAt, 
    DateTime EndsAt, 
    int VenueId, 
    string Speaker, 
    string Description);

public record VenueDto(
    int Id, 
    string Name, 
    string Address, 
    int Capacity, 
    string[] Equipment);

public record RegistrationCountDto(
    int EventId, 
    int Registered);