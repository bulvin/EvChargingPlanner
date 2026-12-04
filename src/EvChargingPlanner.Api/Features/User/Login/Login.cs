using EvChargingPlanner.Api.Data;
using EvChargingPlanner.Api.Services.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EvChargingPlanner.Api.Features.User.Login;

public class Login(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn, ITokenProvider tokens, IOptions<JwtSettings> jwt)
{
    public async Task<LoginResult> Handle(LoginRequest request)
    {
        var user = await users.FindByNameAsync(request.Email!.Trim());
        if (user is null || !(await signIn.CheckPasswordSignInAsync(user, request.Password!, lockoutOnFailure: false)).Succeeded)
            return new InvalidCredentials();

        return new LoginResponse(tokens.Create(user), jwt.Value.ExpiresInMinutes!.Value * 60);
    }
}
