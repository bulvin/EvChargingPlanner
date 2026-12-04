using FluentValidation;

namespace EvChargingPlanner.Api.Features.Reservation.Booking;

public sealed class BookingValidator : AbstractValidator<BookingRequest>
{
    public BookingValidator(TimeProvider clock)
    {
        RuleFor(r => r.ChargerId).NotEmpty();
        RuleFor(r => r.StartsAt).GreaterThanOrEqualTo(_ => clock.GetUtcNow());
        RuleFor(r => r.DurationHours).InclusiveBetween(1, 6);
    }
}
