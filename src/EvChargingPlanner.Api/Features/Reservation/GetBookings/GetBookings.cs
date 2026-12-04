using EvChargingPlanner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Features.Reservation.GetBookings;

public record BookingResponse(Guid Id, DateTimeOffset StartsAt, DateTimeOffset EndsAt, int DurationHours,
    Guid ChargerId, string ChargerName, string Location, DateTimeOffset? CancelledAt);
public record GetBookingsResponse(List<BookingResponse> Items, int Page, int PageSize, int TotalCount)
{
    public bool HasNextPage => (long)Page * PageSize < TotalCount;
    public bool HasPreviousPage => Page > 1;
}

public class GetBookings(PlannerDbContext db)
{
    public async Task<GetBookingsResponse> Handle(Guid userId, int page, int pageSize, CancellationToken cancellationToken)
    {
        var reservations = db.Reservations.Where(r => r.UserId == userId);
        var totalCount = await reservations.CountAsync(cancellationToken);
        var offset = ((long)page - 1) * pageSize;
        if (offset >= totalCount)
            return new GetBookingsResponse([], page, pageSize, totalCount);

        var items = await reservations
            .OrderByDescending(r => r.StartsAt)
            .ThenBy(r => r.Id)
            .Skip((int)offset)
            .Take(pageSize)
            .Select(r => new BookingResponse(r.Id, r.StartsAt, r.StartsAt.AddHours(r.DurationHours),
                r.DurationHours, r.ChargerId, r.Charger.Name, r.Charger.Location, r.CancelledAt))
            .ToListAsync(cancellationToken);

        return new GetBookingsResponse(items, page, pageSize, totalCount);
    }
}
