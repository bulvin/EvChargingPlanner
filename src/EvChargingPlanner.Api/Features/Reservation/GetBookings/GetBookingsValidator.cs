using FluentValidation;

namespace EvChargingPlanner.Api.Features.Reservation.GetBookings;

public class GetBookingsValidator : AbstractValidator<GetBookingsRequest>
{
    public GetBookingsValidator()
    {
        RuleFor(r => r.Page).GreaterThanOrEqualTo(1);
        RuleFor(r => r.PageSize).InclusiveBetween(1, 50);
    }
}
