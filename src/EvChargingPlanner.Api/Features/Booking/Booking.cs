using EvChargingPlanner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Features.Booking;

public record BookingRequest(Guid ChargerId, DateTimeOffset StartsAt, int DurationHours);


public class Booking(PlannerDbContext db)
{
    private static readonly Guid TemporaryUserId = Guid.Parse("96bf3bf8-0687-400f-992e-99eabc8b68aa");

    public async Task<BookingResult> Handle(BookingRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Chargers.AnyAsync(c => c.Id == request.ChargerId, cancellationToken))
            return new ChargerNotFound(request.ChargerId);

        var startsAt = request.StartsAt.ToUniversalTime();
        var endsAt = startsAt.AddHours(request.DurationHours);

        var overlapsExistingReservation = await db.Reservations.AnyAsync(
            reservation => reservation.ChargerId == request.ChargerId
                && reservation.StartsAt < endsAt
                && reservation.StartsAt.AddHours(reservation.DurationHours) > startsAt,
            cancellationToken);

        if (overlapsExistingReservation)
            return new BookingTimeConflict(request.ChargerId);

        var reservation = new Reservation
        {
            ChargerId = request.ChargerId,
            StartsAt = startsAt,
            DurationHours = request.DurationHours,
            UserId = TemporaryUserId
        };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync(cancellationToken);
        return new BookingCreated(reservation.Id);
    }
}
