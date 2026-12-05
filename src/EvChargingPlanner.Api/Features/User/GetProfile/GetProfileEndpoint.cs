using System.Security.Claims;
using EvChargingPlanner.Api.Services.Authentication;

namespace EvChargingPlanner.Api.Features.User.GetProfile;

public static class GetProfileEndpoint
{
    public static IServiceCollection AddGetProfile(this IServiceCollection services) => services.AddScoped<GetProfile>();

    public static void MapGetProfile(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/profile", async Task<IResult> (ClaimsPrincipal principal, GetProfile getProfile) =>
        {
            var result = await getProfile.Handle(principal.GetUserId());
            return result switch
            {
                GetProfileResponse response => Results.Ok(response),
                ProfileUserNotFound error => Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: error.Title,
                    detail: error.Description)
            };
        })
            .WithTags("Profile")
            .WithSummary("Get the signed-in user profile.")
            .RequireAuthorization()
            .Produces<GetProfileResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
