namespace EvChargingPlanner.Api.Features.User.GetProfile;

public union GetProfileResult(GetProfileResponse, ProfileUserNotFound);

public record GetProfileResponse(Guid Id, string Email, string DisplayName);

public record ProfileUserNotFound
{
    public string Title => "User not found";
    public string Description => "The user associated with the access token does not exist.";
}
