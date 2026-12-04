using EvChargingPlanner.Api.Data;

namespace EvChargingPlanner.Api.Services.Authentication;

public interface ITokenProvider
{
    string Create(ApplicationUser user);
}