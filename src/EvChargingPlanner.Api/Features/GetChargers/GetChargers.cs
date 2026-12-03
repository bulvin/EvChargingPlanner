using EvChargingPlanner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Features.GetChargers;

public record ChargerResponse(Guid Id, string Name, string Location);

public class GetChargers(PlannerDbContext db)
{
    public Task<List<ChargerResponse>> Handle(CancellationToken cancellationToken) =>
        db.Chargers
            .Select(c => new ChargerResponse(c.Id, c.Name, c.Location))
            .ToListAsync(cancellationToken);
}
