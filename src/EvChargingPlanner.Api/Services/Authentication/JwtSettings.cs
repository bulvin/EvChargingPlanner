using Microsoft.IdentityModel.Tokens;

namespace EvChargingPlanner.Api.Services.Authentication;

public class JwtSettings
{
    public const string Section = "Jwt";
    public const string Algorithm = SecurityAlgorithms.HmacSha256;

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string SigningKey { get; init; } = string.Empty;
    public int? ExpiresInMinutes { get; init; }

    public bool HasValidSigningKey()
    {
        if (string.IsNullOrEmpty(SigningKey))
            return false;

        var key = new byte[128];
        return Convert.TryFromBase64String(SigningKey, key, out var length) && length >= 32;
    }

    public SymmetricSecurityKey CreateSigningKey() => new(Convert.FromBase64String(SigningKey));
}
