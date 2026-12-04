using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EvChargingPlanner.Api.Data;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EvChargingPlanner.Api.Services.Authentication;

public class Jwt(IOptions<JwtSettings> options, TimeProvider clock) : ITokenProvider
{
    public string Create(ApplicationUser user)
    {
        var settings = options.Value;
        var now = clock.GetUtcNow();
        var token = new JwtSecurityToken(
            settings.Issuer, settings.Audience,
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email!)
            ],
            now.UtcDateTime, now.AddMinutes(settings.ExpiresInMinutes!.Value).UtcDateTime,
            new SigningCredentials(settings.CreateSigningKey(), JwtSettings.Algorithm));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
