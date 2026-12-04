using EvChargingPlanner.Api.Data;
using Microsoft.AspNetCore.Identity;

namespace EvChargingPlanner.Api.Features.User.GetProfile;

public class GetProfile(UserManager<ApplicationUser> users)
{
    public async Task<GetProfileResult> Handle(Guid userId)
    {
        var user = await users.FindByIdAsync(userId.ToString());
       
        if (user is null)
            return new ProfileUserNotFound();

        return new GetProfileResponse(user.Id, user.Email!, user.DisplayName);
    }
}
