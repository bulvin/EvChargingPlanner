using EvChargingPlanner.Api.Common;
using EvChargingPlanner.Api.Features.GetChargerSlots;
using EvChargingPlanner.Api.Features.User.Register;
using EvChargingPlanner.Api.Features.User.Login;
using EvChargingPlanner.Api.Services.Authentication;
using EvChargingPlanner.Api.Features.Reservation.Booking;
using EvChargingPlanner.Api.Common.Extensions;
using EvChargingPlanner.Api.Data;
using EvChargingPlanner.Api.Features.GetChargers;
using EvChargingPlanner.Api.Features.Reservation.GetBookings;
using EvChargingPlanner.Api.Features.Reservation.CancelBooking;
using Microsoft.EntityFrameworkCore;
using EvChargingPlanner.Api.Features.FindBestChargingWindow;
using EvChargingPlanner.Api.Features.GetGenerationMix;
using EvChargingPlanner.Api.Features.User.GetProfile;
using Refit;
using EvChargingPlanner.Api.Services.CarbonIntensity;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApiWithAuth();
builder.Services.AddFrontendCors(builder.Configuration);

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
    .AddGetChargerSlots()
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
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.ApplyMigrations();
}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", () => Results.Content(
    """
    <!doctype html>
    <html lang="en">
    <head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>EV Charging Planner API</title></head>
    <body>
        <h1>EV Charging Planner API works</h1>
        <p><a href="/scalar/v1">Open API documentation</a></p>
    </body>
    </html>
    """, "text/html")).ExcludeFromDescription();

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapLogin();
app.MapRegister();
app.MapGetProfile();
app.MapGetGenerationMix();
app.MapFindBestChargingWindow();
app.MapGetChargers();
app.MapGetChargerSlots();
app.MapBooking();
app.MapGetBookings();
app.MapCancelBooking();

app.Run();

public partial class Program { }










