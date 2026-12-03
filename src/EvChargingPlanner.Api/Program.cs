using EvChargingPlanner.Api.Features.Booking;
using FluentValidation;
using EvChargingPlanner.Api.Common.Extensions;
using EvChargingPlanner.Api.Data;
using EvChargingPlanner.Api.Features.GetChargers;
using Microsoft.EntityFrameworkCore;
using EvChargingPlanner.Api.Features.FindBestChargingWindow;
using EvChargingPlanner.Api.Features.GetGenerationMix;
using Refit;
using EvChargingPlanner.Api.Services.CarbonIntensity;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PlannerDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Planner"));
    if (builder.Environment.IsDevelopment())
        options.UseSeeding((context, _) => DevelopmentSeed.Apply((PlannerDbContext)context));
});
builder.Services.AddScoped<GetChargers>();
builder.Services.AddScoped<Booking>();
builder.Services.AddScoped<IValidator<BookingRequest>, BookingValidator>();
builder.Services.AddOpenApi();
builder.Services.AddRefitClient<ICarbonIntensityApi>()
    .ConfigureHttpClient(client => client.BaseAddress = new Uri("https://api.carbonintensity.org.uk"));
builder.Services.AddScoped<CarbonIntensityService>();
builder.Services.AddScoped<GetGenerationMix>();
builder.Services.AddScoped<FindBestChargingWindow>();

builder.Services.AddSingleton(TimeProvider.System);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.ApplyMigrations();

    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/", () => "EvChargingPlanner API works!");
app.MapGet("/generation-mix", async (GetGenerationMix query, CancellationToken cancellationToken = default) =>
{
    var generation = await query.Handle(cancellationToken);
   
    return Results.Ok(generation);
});

app.MapGet("/best-charging-window", async (int chargingHours, FindBestChargingWindow query, CancellationToken cancellationToken = default) =>
{
    var result = await query.Handle(chargingHours, cancellationToken);
    return Results.Ok(result);
});

app.MapGet("/chargers", (GetChargers query, CancellationToken cancellationToken) =>
    query.Handle(cancellationToken));

app.MapPost("/bookings", async Task<IResult> (BookingRequest request, Booking booking,
    IValidator<BookingRequest> validator, CancellationToken cancellationToken) =>
{
    var validation = await validator.ValidateAsync(request, cancellationToken);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    try
    {
        var reservation = await booking.Handle(request, cancellationToken);
        return reservation is null ? Results.NotFound() : Results.Created((string?)null, reservation);
    }
    catch (BookingConflictException exception)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Reservation conflict",
            detail: exception.Message);
    }
}).ProducesProblem(StatusCodes.Status409Conflict);

app.Run();
