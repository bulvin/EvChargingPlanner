using System.Security.Claims;
using EvChargingPlanner.Api.Features.GetProfile;
using EvChargingPlanner.Api.Features.Login;
using EvChargingPlanner.Api.Features.Register;
using EvChargingPlanner.Api.Services.Authentication;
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


builder.Services.AddOpenApiWithAuth();

builder.Services.AddDbContext<PlannerDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Planner"));
    if (builder.Environment.IsDevelopment())
        options.UseSeeding((context, _) => DevelopmentSeed.Apply((PlannerDbContext)context));
});
builder.Services.AddAccountAuthentication(builder.Configuration);
builder.Services.AddLogin();
builder.Services.AddRegister();
builder.Services.AddGetProfile();
builder.Services.AddScoped<GetChargers>();
builder.Services.AddScoped<Booking>();
builder.Services.AddScoped<IValidator<BookingRequest>, BookingValidator>();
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

app.UseAuthentication();
app.UseAuthorization();
app.MapLogin();
app.MapRegister();
app.MapGetProfile();

app.MapGet("/", () => "EvChargingPlanner API works!");
app.MapGet("/generation-mix", async Task<IResult> (GetGenerationMix query, CancellationToken cancellationToken = default) =>
{
    var generation = await query.Handle(cancellationToken);
   
    return generation switch
    {
        GetGenerationMixResponse result => Results.Ok(result),
        CarbonIntensityErrorResponse errorResponse => Results.Problem(
            statusCode: errorResponse.StatusCode == System.Net.HttpStatusCode.BadRequest
                ? StatusCodes.Status400BadRequest
                : StatusCodes.Status502BadGateway,
            title: errorResponse.Error.Code,
            detail: errorResponse.Error.Message),
        CarbonIntensityUnavailable error => Results.Problem(
            statusCode: StatusCodes.Status502BadGateway,
            title: CarbonIntensityUnavailable.Title,
            detail: error.Description)
    };
})
    .Produces<GetGenerationMixResponse>()
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status502BadGateway);

app.MapGet("/best-charging-window", async Task<IResult> (int chargingHours, FindBestChargingWindow query, CancellationToken cancellationToken = default) =>
{
    var result = await query.Handle(chargingHours, cancellationToken);
    return result switch
    {
        BestChargingWindowResponse window => Results.Ok(window),
        CarbonIntensityErrorResponse errorResponse => Results.Problem(
            statusCode: errorResponse.StatusCode == System.Net.HttpStatusCode.BadRequest
                ? StatusCodes.Status400BadRequest
                : StatusCodes.Status502BadGateway,
            title: errorResponse.Error.Code,
            detail: errorResponse.Error.Message),
        InvalidChargingDuration error => Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: InvalidChargingDuration.Title,
            detail: error.Description),
        ChargingWindowUnavailable error => Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: ChargingWindowUnavailable.Title,
            detail: error.Description),
        CarbonIntensityUnavailable error => Results.Problem(
            statusCode: StatusCodes.Status502BadGateway,
            title: CarbonIntensityUnavailable.Title,
            detail: error.Description)
    };
})
    .Produces<BestChargingWindowResponse>()
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status502BadGateway);

app.MapGet("/chargers", (GetChargers query, CancellationToken cancellationToken) =>
    query.Handle(cancellationToken));

app.MapPost("/bookings", async Task<IResult> (BookingRequest request, Booking booking, ClaimsPrincipal user,
    IValidator<BookingRequest> validator, CancellationToken cancellationToken) =>
{
    var validation = await validator.ValidateAsync(request, cancellationToken);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await booking.Handle(request, user, cancellationToken);
    return result switch
    {
        BookingCreated created => Results.Created((string?)null, created.ReservationId),
        ChargerNotFound notFound => Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: notFound.Title,
            detail: notFound.Description),
        BookingTimeConflict conflict => Results.Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: conflict.Title,
            detail: conflict.Description)
    };
})
    .RequireAuthorization()
    .Produces(StatusCodes.Status401Unauthorized)
    .Produces<Guid>(StatusCodes.Status201Created)
    .ProducesValidationProblem()
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict);

app.Run();
