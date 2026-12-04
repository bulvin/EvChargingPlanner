using Microsoft.AspNetCore.Identity;

namespace EvChargingPlanner.Api.Data;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;
}
