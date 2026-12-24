using GCTL.Core.Identity;
using Microsoft.AspNetCore.Identity;

namespace GCTL.Data.Identity;

internal static class IdentityProfileMapper
{
    public static async Task<IdentityUserProfile> ToProfileAsync(
        GCTLUser user,
        UserManager<GCTLUser> userManager)
    {
        var roles = await userManager.GetRolesAsync(user);
        return new IdentityUserProfile(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email ?? string.Empty,
            user.DisplayName,
            user.Department,
            user.JobTitle,
            user.Status,
            user.EmailConfirmed,
            user.CreatedAtUtc,
            user.UpdatedAtUtc,
            Array.AsReadOnly(roles.Order(StringComparer.OrdinalIgnoreCase).ToArray()));
    }
}
