using System.Security.Claims;
using FluentValidation;

namespace EvChargingPlanner.Api.Features.Reservation.Booking;

public record BookingRequest(Guid ChargerId, DateTimeOffset StartsAt, int DurationHours);

public static class BookingEndpoint
{
    public static IServiceCollection AddBooking(this IServiceCollection services)
    {
        services.AddScoped<Booking>();
        services.AddScoped<IValidator<BookingRequest>, BookingValidator>();

        return services;
    }

    public static void MapBooking(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/bookings", async Task<IResult> (BookingRequest request, Booking booking, ClaimsPrincipal user,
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
            .WithTags("Reservations")
            .WithSummary("Create a reservation for a charger.")
            .RequireAuthorization()
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces<Guid>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
