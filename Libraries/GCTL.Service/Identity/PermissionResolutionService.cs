using GCTL.Core.Identity;

namespace GCTL.Service.Identity;

internal sealed class PermissionResolutionService(IIdentityManagementStore store)
    : IPermissionResolver
{
    public Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        string userId,
        CancellationToken cancellationToken) =>
        store.GetPermissionsForUserAsync(userId, cancellationToken);

    public Task<bool> HasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken) =>
        store.UserHasPermissionAsync(userId, permissionName, cancellationToken);
}
