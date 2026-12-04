namespace EvChargingPlanner.Api.Data;

public class Reservation
{
    public Guid Id { get; set; }
    public Guid ChargerId { get; set; }
    public Charger Charger { get; set; } = null!;
    public Guid UserId { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public int DurationHours { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
}
