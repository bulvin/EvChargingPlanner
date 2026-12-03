namespace EvChargingPlanner.Api.Features.Booking;

public sealed class BookingConflictException(Exception? innerException = null)
    : Exception("The charger is already reserved during the requested time.", innerException);
