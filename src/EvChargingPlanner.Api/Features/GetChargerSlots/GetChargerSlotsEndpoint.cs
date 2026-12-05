using FluentValidation;

namespace EvChargingPlanner.Api.Features.GetChargerSlots;

public record GetChargerSlotsRequest(Guid Id, DateTimeOffset From, DateTimeOffset To);

public static class GetChargerSlotsEndpoint
{
    public static IServiceCollection AddGetChargerSlots(this IServiceCollection services)
    {
        services.AddScoped<GetChargerSlots>();
        services.AddScoped<IValidator<GetChargerSlotsRequest>, GetChargerSlotsValidator>();
        return services;
    }

    public static void MapGetChargerSlots(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/chargers/{id:guid}/booked-slots", async Task<IResult> (
            [AsParameters] GetChargerSlotsRequest request, GetChargerSlots query,
            IValidator<GetChargerSlotsRequest> validator, CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());
            if (!await query.ChargerExists(request.Id, ct))
                return Results.Problem(statusCode: StatusCodes.Status404NotFound,
                    title: "Charger not found", detail: "The selected charger no longer exists.");

            return Results.Ok(await query.Handle(request.Id, request.From.ToUniversalTime(), request.To.ToUniversalTime(), ct));
        })
        .WithTags("Chargers")
        .WithSummary("Get reserved time slots for a charger within a date range.")
        .RequireAuthorization()
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<List<BookedSlotResponse>>()
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);
    }
}
