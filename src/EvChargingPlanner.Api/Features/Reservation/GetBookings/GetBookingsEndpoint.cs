using System.Security.Claims;
using EvChargingPlanner.Api.Services.Authentication;
using FluentValidation;

namespace EvChargingPlanner.Api.Features.Reservation.GetBookings;

public record GetBookingsRequest(int Page = 1, int PageSize = 20);

public static class GetBookingsEndpoint
{
    public static IServiceCollection AddGetBookings(this IServiceCollection services)
    {
        services.AddScoped<GetBookings>();
        services.AddScoped<IValidator<GetBookingsRequest>, GetBookingsValidator>();
        return services;
    }

    public static void MapGetBookings(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/bookings", async Task<IResult> ([AsParameters] GetBookingsRequest request, ClaimsPrincipal user, GetBookings query,
            IValidator<GetBookingsRequest> validator, CancellationToken cancellationToken = default) =>
        {
            var validation = await validator.ValidateAsync(request, cancellationToken);
            if (!validation.IsValid)
                return Results.ValidationProblem(validation.ToDictionary());

            return Results.Ok(await query.Handle(user.GetUserId(), request.Page, request.PageSize, cancellationToken));
        })
            .WithTags("Reservations")
            .WithSummary("Get a paginated list of your reservations.")
            .RequireAuthorization()
            .Produces<GetBookingsResponse>()
            .ProducesValidationProblem()
            .Produces(StatusCodes.Status401Unauthorized);
    }
}
