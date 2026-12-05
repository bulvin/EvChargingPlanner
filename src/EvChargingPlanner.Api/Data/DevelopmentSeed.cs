using Microsoft.AspNetCore.Identity;

namespace EvChargingPlanner.Api.Data;

internal static class DevelopmentSeed
{
    // These credentials are for the Development environment only.
    private const string UserPassword = "Dev!Password123";

    internal static void Apply(PlannerDbContext db)
    {
        Charger[] examples =
        [
            new() { Id = Guid.Parse("71b2525c-e071-4773-bb75-000000000001"), Name = "EV-01", Location = "Warsaw, Car Park A" },
            new() { Id = Guid.Parse("71b2525c-e071-4773-bb75-000000000002"), Name = "EV-02", Location = "Krakow, Car Park B" },
            new() { Id = Guid.Parse("71b2525c-e071-4773-bb75-000000000003"), Name = "EV-03", Location = "Gdansk, Car Park C" }
        ];

        foreach (var charger in examples)
        {
            var existing = db.Chargers.Find(charger.Id);
            if (existing is null)
                db.Chargers.Add(charger);
            else
                existing.Location = charger.Location;
        }

        ApplicationUser[] users =
        [
            new()
            {
                Id = Guid.Parse("82c3636d-f182-4884-cc86-000000000001"),
                Email = "john@example.com",
                UserName = "john@example.com",
                DisplayName = "John Doe"
            },
            new()
            {
                Id = Guid.Parse("82c3636d-f182-4884-cc86-000000000002"),
                Email = "sam@example.com",
                UserName = "sam@example.com",
                DisplayName = "Sam House"
            }
        ];

        var normalizer = new UpperInvariantLookupNormalizer();
        var hasher = new PasswordHasher<ApplicationUser>();

        foreach (var user in users)
        {
            user.NormalizedEmail = normalizer.NormalizeEmail(user.Email);
            user.NormalizedUserName = normalizer.NormalizeName(user.UserName);

            if (db.Users.Any(existing => existing.NormalizedEmail == user.NormalizedEmail
                || existing.NormalizedUserName == user.NormalizedUserName || existing.Id == user.Id))
                continue;

            user.SecurityStamp = Guid.NewGuid().ToString();
            user.ConcurrencyStamp = Guid.NewGuid().ToString();
            user.PasswordHash = hasher.HashPassword(user, UserPassword);
            db.Users.Add(user);
        }

        db.SaveChanges();
    }
}
