namespace EvChargingPlanner.Api.Data;

internal static class DevelopmentSeed
{
    internal static void Apply(PlannerDbContext db)
    {
        Charger[] examples =
        [
            new() { Id = Guid.Parse("71b2525c-e071-4773-bb75-000000000001"), Name = "EV-01", Location = "Warszawa, parking A" },
            new() { Id = Guid.Parse("71b2525c-e071-4773-bb75-000000000002"), Name = "EV-02", Location = "Kraków, parking B" },
            new() { Id = Guid.Parse("71b2525c-e071-4773-bb75-000000000003"), Name = "EV-03", Location = "Gdańsk, parking C" }
        ];

        foreach (var charger in examples)
        {
            if (db.Chargers.Find(charger.Id) is null)
                db.Chargers.Add(charger);
        }

        db.SaveChanges();
    }
}
