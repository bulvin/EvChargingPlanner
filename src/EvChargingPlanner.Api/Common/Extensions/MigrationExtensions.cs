using EvChargingPlanner.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Common.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        using var dbContext =
            scope.ServiceProvider.GetRequiredService<PlannerDbContext>();

        dbContext.Database.Migrate();
    }
}