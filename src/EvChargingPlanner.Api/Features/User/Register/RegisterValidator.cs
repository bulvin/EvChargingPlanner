using FluentValidation;

namespace EvChargingPlanner.Api.Features.User.Register;

public class RegisterValidator : AbstractValidator<RegisterRequest>
{
    public RegisterValidator()
    {
        RuleFor(request => request.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Enter an email address.")
            .EmailAddress().WithMessage("Enter a valid email address.")
            .OverridePropertyName("email");


        RuleFor(request => request.DisplayName)
            .NotEmpty().WithMessage("Enter a display name.")
            .OverridePropertyName("displayName");

        RuleFor(request => request.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Enter a password.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
            .OverridePropertyName("password");
    }
}
