using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EvChargingPlanner.Api.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EvChargingPlanner.Api.Services.Authentication;

internal static class AuthenticationExtensions
{
    internal static void AddAccountAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<PlannerDbContext>()
            .AddSignInManager();

        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.Issuer), "Set Jwt:Issuer.")
            .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.Audience), "Set Jwt:Audience.")
            .Validate(jwt => jwt.ExpiresInMinutes is > 0 and <= int.MaxValue / 60, "Set Jwt:ExpiresInMinutes to a positive number representable as seconds in an Int32.")
            .Validate(jwt => jwt.HasValidSigningKey(), "Set Jwt:SigningKey to a base64-encoded random key of 32 to 128 bytes.")
            .ValidateOnStart();

        services.AddSingleton<ITokenProvider, Jwt>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = jwt.CreateSigningKey(),
                    ValidateIssuerSigningKey = true,
                    ValidAlgorithms = [JwtSettings.Algorithm],
                    ClockSkew = TimeSpan.Zero
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (!TryGetUserId(context.Principal, out _))
                            context.Fail("Invalid token subject.");

                        return Task.CompletedTask;
                    }
                };
            });
        services.AddAuthorization();
    }

    internal static Guid GetUserId(this ClaimsPrincipal principal) =>
        TryGetUserId(principal, out var id)
            ? id
            : throw new ApplicationException("User id is unavailable");

    private static bool TryGetUserId(ClaimsPrincipal? principal, out Guid id) =>
        Guid.TryParse(principal?.FindFirstValue(JwtRegisteredClaimNames.Sub), out id) && id != Guid.Empty;
}
