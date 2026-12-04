using EvChargingPlanner.Api.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EvChargingPlanner.Api.Features.User.Register;

public class Register(UserManager<ApplicationUser> users)
{
    public async Task<RegisterResult> Handle(RegisterRequest request)
    {
        var email = request.Email!.Trim();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = email,
            UserName = email,
            DisplayName = request.DisplayName!.Trim()
        };

        IdentityResult result;
        try
        {
            result = await users.CreateAsync(user, request.Password!);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
                   { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "UserNameIndex" })
        {
            return new DuplicateEmail();
        }

        if (result.Succeeded)
            return new RegisterResponse(user.Id, email, user.DisplayName);

        if (result.Errors.Any(error => error.Code is "DuplicateUserName" or "DuplicateEmail"))
            return new DuplicateEmail();

        return new InvalidRegistration(result.Errors
            .GroupBy(error => error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "email")
            .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray()));
    }
}
