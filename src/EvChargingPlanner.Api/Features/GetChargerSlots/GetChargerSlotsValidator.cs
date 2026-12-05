using FluentValidation;

namespace EvChargingPlanner.Api.Features.GetChargerSlots;

public sealed class GetChargerSlotsValidator : AbstractValidator<GetChargerSlotsRequest>
{
    public GetChargerSlotsValidator()
    {
        RuleFor(r => r.To)
            .GreaterThan(r => r.From)
            .WithMessage("The end must be after the start.");
    }
}

