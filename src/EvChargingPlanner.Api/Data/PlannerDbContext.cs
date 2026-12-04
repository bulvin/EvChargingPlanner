using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EvChargingPlanner.Api.Data;

public class PlannerDbContext(DbContextOptions<PlannerDbContext> options) : IdentityUserContext<ApplicationUser, Guid>(options)
{
    public DbSet<Charger> Chargers => Set<Charger>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PlannerDbContext).Assembly);
    }
}
