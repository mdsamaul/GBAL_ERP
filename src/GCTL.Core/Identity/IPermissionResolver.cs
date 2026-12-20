namespace GCTL.Core.Identity;

public interface IPermissionResolver
{
    Task<IReadOnlyCollection<string>> GetPermissionsAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<bool> HasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken);
}
