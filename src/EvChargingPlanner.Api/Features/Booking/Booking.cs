using System.Security.Claims;
using EvChargingPlanner.Api.Data;
using EvChargingPlanner.Api.Services.Authentication;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Features.Booking;

public record BookingRequest(Guid ChargerId, DateTimeOffset StartsAt, int DurationHours);

public class Booking(PlannerDbContext db)
{
    public async Task<BookingResult> Handle(BookingRequest request, ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var userId = user.GetUserId();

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
            UserId = userId
        };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync(cancellationToken);
        return new BookingCreated(reservation.Id);
    }
}
