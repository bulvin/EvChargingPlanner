using EvChargingPlanner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Features.GetChargerSlots;

public record BookedSlotResponse(DateTimeOffset StartsAt, DateTimeOffset EndsAt);

public class GetChargerSlots(PlannerDbContext db)
{
    public Task<bool> ChargerExists(Guid id, CancellationToken ct) => db.Chargers.AnyAsync(c => c.Id == id, ct);

    public Task<List<BookedSlotResponse>> Handle(Guid id, DateTimeOffset from, DateTimeOffset to, CancellationToken ct) =>
        db.Reservations.AsNoTracking()
            .Where(r => r.ChargerId == id && r.CancelledAt == null
                && r.StartsAt < to && r.StartsAt.AddHours(r.DurationHours) > from)
            .OrderBy(r => r.StartsAt)
            .Select(r => new BookedSlotResponse(r.StartsAt, r.StartsAt.AddHours(r.DurationHours)))
            .ToListAsync(ct);
}
