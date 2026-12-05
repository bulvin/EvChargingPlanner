using System.Security.Claims;
using EvChargingPlanner.Api.Services.Authentication;

namespace EvChargingPlanner.Api.Features.Reservation.CancelBooking;

public static class CancelBookingEndpoint
{
    public static IServiceCollection AddCancelBooking(this IServiceCollection services)
    {
        services.AddScoped<CancelBooking>();
        return services;
    }

    public static void MapCancelBooking(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapDelete("/bookings/{id:guid}", async Task<IResult> (Guid id, ClaimsPrincipal user,
            CancelBooking cancelBooking, CancellationToken cancellationToken) =>
        {
            var result = await cancelBooking.Handle(id, user.GetUserId(), cancellationToken);
            return result switch
            {
                BookingCancelled => Results.NoContent(),
                BookingNotFound => Results.Problem(statusCode: StatusCodes.Status404NotFound,
                    title: "Booking not found", detail: $"Booking '{id}' does not exist."),
                BookingAlreadyStarted => Results.Problem(statusCode: StatusCodes.Status409Conflict,
                    title: "Booking already started", detail: "Only bookings that have not started can be cancelled.")
            };
        })
            .WithTags("Reservations")
            .WithSummary("Cancel your reservation before it starts.")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
