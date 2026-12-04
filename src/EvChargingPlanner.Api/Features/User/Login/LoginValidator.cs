using FluentValidation;

namespace EvChargingPlanner.Api.Features.User.Login;

public class LoginValidator : AbstractValidator<LoginRequest>
{
    public LoginValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(request => request.Password).NotEmpty();
    }
}
