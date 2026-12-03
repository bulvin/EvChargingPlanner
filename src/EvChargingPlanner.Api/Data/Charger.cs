namespace EvChargingPlanner.Api.Data;

public class Charger
{
    public Guid Id { get; set; }
    public required string Name { get; set; } 
    public required string Location { get; set; }
}