using EvChargingPlanner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Features.Reservation.CancelBooking;

public union CancelBookingResult(BookingCancelled, BookingNotFound, BookingAlreadyStarted);
public record BookingCancelled;
public record BookingNotFound;
public record BookingAlreadyStarted;

public class CancelBooking(PlannerDbContext db, TimeProvider clock)
{
    public async Task<CancelBookingResult> Handle(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var reservation = db.Reservations.Where(r => r.Id == id && r.UserId == userId);
        var updated = await reservation
            .Where(r => r.CancelledAt == null && r.StartsAt > now)
            .ExecuteUpdateAsync(setters => setters.SetProperty(r => r.CancelledAt, (DateTimeOffset?)now),
                cancellationToken);

        if (updated > 0)
            return new BookingCancelled();

        var existing = await reservation.Select(r => new { r.CancelledAt }).SingleOrDefaultAsync(cancellationToken);
        if (existing is null)
            return new BookingNotFound();

        return existing.CancelledAt is not null ? new BookingCancelled() : new BookingAlreadyStarted();
    }
}
