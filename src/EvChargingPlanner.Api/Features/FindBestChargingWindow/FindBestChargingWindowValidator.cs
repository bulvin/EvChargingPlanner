using FluentValidation;

namespace EvChargingPlanner.Api.Features.FindBestChargingWindow;

public class FindBestChargingWindowValidator : AbstractValidator<FindBestChargingWindowRequest>
{
    public FindBestChargingWindowValidator()
    {
        RuleFor(request => request.ChargingHours)
            .InclusiveBetween(1, 6)
            .WithMessage("Charging hours must be between 1 and 6");
    }
}