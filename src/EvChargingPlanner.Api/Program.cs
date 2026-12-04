using EvChargingPlanner.Api.Features.GetProfile;
using EvChargingPlanner.Api.Features.Login;
using EvChargingPlanner.Api.Features.Register;
using EvChargingPlanner.Api.Services.Authentication;
using EvChargingPlanner.Api.Features.Booking;
using EvChargingPlanner.Api.Common.Extensions;
using EvChargingPlanner.Api.Data;
using EvChargingPlanner.Api.Features.GetChargers;
using EvChargingPlanner.Api.Features.GetBookings;
using EvChargingPlanner.Api.Features.CancelBooking;
using Microsoft.EntityFrameworkCore;
using EvChargingPlanner.Api.Features.FindBestChargingWindow;
using EvChargingPlanner.Api.Features.GetGenerationMix;
using Refit;
using EvChargingPlanner.Api.Services.CarbonIntensity;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApiWithAuth();

builder.Services.AddDbContext<PlannerDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Planner"));
    if (builder.Environment.IsDevelopment())
        options.UseSeeding((context, _) => DevelopmentSeed.Apply((PlannerDbContext)context));
});
builder.Services.AddAccountAuthentication(builder.Configuration);
builder.Services
    .AddLogin()
    .AddRegister()
    .AddGetProfile()
    .AddGetChargers()
    .AddBooking()
    .AddGetBookings()
    .AddCancelBooking()
    .AddGetGenerationMix()
    .AddFindBestChargingWindow();

builder.Services.AddRefitClient<ICarbonIntensityApi>()
    .ConfigureHttpClient(client => client.BaseAddress = new Uri("https://api.carbonintensity.org.uk"));
builder.Services.AddScoped<CarbonIntensityService>();

builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.ApplyMigrations();

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapLogin();
app.MapRegister();
app.MapGetProfile();
app.MapGetGenerationMix();
app.MapFindBestChargingWindow();
app.MapGetChargers();
app.MapBooking();
app.MapGetBookings();
app.MapCancelBooking();

app.Run();

public partial class Program { }
