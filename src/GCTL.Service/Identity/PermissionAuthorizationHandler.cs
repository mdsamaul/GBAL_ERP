using System.Security.Claims;
using GCTL.Core.Identity;
using Microsoft.AspNetCore.Authorization;

namespace GCTL.Service.Identity;

public sealed class PermissionAuthorizationHandler(IPermissionResolver permissionResolver)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        if (await permissionResolver.HasPermissionAsync(
                userId,
                requirement.PermissionName,
                CancellationToken.None))
        {
            context.Succeed(requirement);
        }
    }
}
