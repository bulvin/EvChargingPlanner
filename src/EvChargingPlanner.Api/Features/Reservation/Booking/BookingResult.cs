namespace EvChargingPlanner.Api.Features.Reservation.Booking;

public union BookingResult(BookingCreated, ChargerNotFound, BookingTimeConflict);

public record BookingCreated(Guid ReservationId);

public record ChargerNotFound(Guid ChargerId)
{
    public string Title => "Charger not found";
    public string Description => "The selected charger no longer exists.";
}

public record BookingTimeConflict(Guid ChargerId)
{
    public string Title => "Reservation conflict";
    public string Description => "The selected charger is already reserved during the requested time. Please choose another time or charger.";
}

