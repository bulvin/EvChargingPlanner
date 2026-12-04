using EvChargingPlanner.Api.Features.User.Register;
using System.Net;
using System.Net.Http.Headers;
using EvChargingPlanner.Api.Data;
using EvChargingPlanner.Api.Features.User.Login;
using EvChargingPlanner.Api.Services.CarbonIntensity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Refit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;

namespace EvChargingPlanner.Api.Tests;

public class FixedClock : TimeProvider
{
    public static readonly DateTimeOffset Now = new(2030, 1, 10, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
}

public class ForecastHandler : HttpMessageHandler
{
    public Func<HttpRequestMessage, HttpResponseMessage> Respond { get; set; } =
        _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new { data = Array.Empty<object>() }) };
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = Respond(request);
        response.RequestMessage = request;
        return Task.FromResult(response);
    }
}

public class ApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    public ForecastHandler Forecast { get; } = new();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Planner"] = connectionString,
            ["Jwt:Issuer"] = "tests",
            ["Jwt:Audience"] = "tests",
            ["Jwt:SigningKey"] = Convert.ToBase64String(new byte[64]),
            ["Jwt:ExpiresInMinutes"] = "60"
        }));
        
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(new FixedClock());
            services.RemoveAll<ICarbonIntensityApi>();
            services.AddSingleton(RestService.For<ICarbonIntensityApi>(new HttpClient(Forecast)
                { BaseAddress = new Uri("https://forecast.test") }));

            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                options.TokenValidationParameters.LifetimeValidator = (notBefore, expires, _, _) =>
                    notBefore <= FixedClock.Now.UtcDateTime && expires > FixedClock.Now.UtcDateTime);
        });
    }
}

public class DatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer database = new PostgreSqlBuilder("postgres:17-alpine").Build();
    public ApiFactory Factory { get; private set; } = null!;
    
    public async Task InitializeAsync()
    {
        await database.StartAsync();
        Factory = new ApiFactory(database.GetConnectionString());
        using var scope = Factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<PlannerDbContext>().Database.MigrateAsync();
    }
    
    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await database.DisposeAsync();
    }
}

[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>;

public record TestUser(HttpClient Client, Guid Id);
public static class TestData
{
    public const string Password = "Test!Password123";
    public static async Task<TestUser> User(ApiFactory factory)
    {
        var client = factory.CreateClient();
        var email = $"{Guid.NewGuid():N}@example.com";
        var registration = await client.PostAsJsonAsync("/register", new RegisterRequest(email, Password, "Test User"));
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);
        
        var user = (await registration.Content.ReadFromJsonAsync<RegisterResponse>())!;
        var login = await client.PostAsJsonAsync("/login", new LoginRequest(email, Password));
        login.EnsureSuccessStatusCode();
        var token = (await login.Content.ReadFromJsonAsync<LoginResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        return new TestUser(client, user.Id);
    }
    
    public static async Task<Charger> Charger(ApiFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PlannerDbContext>();
        var charger = new Charger { Id = Guid.NewGuid(), Name = "Test charger", Location = "Warsaw" };
        db.Chargers.Add(charger);
        await db.SaveChangesAsync();
        return charger;
    }
    
    public static async Task<Reservation> Reservation(ApiFactory factory, Guid userId, Guid chargerId,
        DateTimeOffset startsAt, DateTimeOffset? cancelledAt = null)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PlannerDbContext>();
        var reservation = new Reservation { Id = Guid.NewGuid(), UserId = userId, ChargerId = chargerId,
            StartsAt = startsAt, DurationHours = 1, CancelledAt = cancelledAt };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();
        return reservation;
    }
}
