namespace EvChargingPlanner.Api.Features.Reservation.Booking;

public union BookingResult(BookingCreated, ChargerNotFound, BookingTimeConflict);

public record BookingCreated(Guid ReservationId);

public record ChargerNotFound(Guid ChargerId)
{
    public string Title => "Charger not found";
    public string Description => $"Charger '{ChargerId}' does not exist.";
}

public record BookingTimeConflict(Guid ChargerId)
{
    public string Title => "Reservation conflict";
    public string Description => $"Charger '{ChargerId}' is already reserved during the requested time.";
}
