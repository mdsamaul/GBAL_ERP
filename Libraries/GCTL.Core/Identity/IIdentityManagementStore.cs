using GCTL.Core.Pagination;
using GCTL.Core.Results;

namespace GCTL.Core.Identity;

public interface IIdentityManagementStore
{
    Task<IdentityUserStatistics> GetUserStatisticsAsync(CancellationToken cancellationToken);

    Task<PaginationResponse<IdentityUserProfile>> GetUsersAsync(
        PaginationRequest request,
        CancellationToken cancellationToken);

    Task<IdentityUserProfile?> GetUserAsync(string userId, CancellationToken cancellationToken);

    Task<IdentityUserProfile?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken);

    Task<Result<IdentityUserProfile>> CreateUserAsync(
        NewIdentityUser user,
        CancellationToken cancellationToken);

    Task<Result<IdentityUserProfile>> UpdateUserAsync(
        string userId,
        UpdateIdentityUser update,
        CancellationToken cancellationToken);

    Task<Result> DeleteUserAsync(string userId, CancellationToken cancellationToken);

    Task<Result> ChangePasswordAsync(
        string userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken);

    Task<Result> SetUserStatusAsync(
        string userId,
        UserAccountStatus status,
        CancellationToken cancellationToken);

    Task<Result> AssignRoleAsync(
        string userId,
        string roleId,
        CancellationToken cancellationToken);

    Task<Result> RemoveRoleAsync(
        string userId,
        string roleId,
        CancellationToken cancellationToken);

    Task<bool> UserHasRoleAsync(
        string userId,
        string roleName,
        CancellationToken cancellationToken);

    Task<int> CountActiveUsersInRoleAsync(
        string roleName,
        CancellationToken cancellationToken);

    Task<PaginationResponse<IdentityRoleProfile>> GetRolesAsync(
        PaginationRequest request,
        CancellationToken cancellationToken);

    Task<IdentityRoleProfile?> GetRoleAsync(
        string roleId,
        CancellationToken cancellationToken);

    Task<Result<IdentityRoleProfile>> CreateRoleAsync(
        string name,
        CancellationToken cancellationToken);

    Task<Result<IdentityRoleProfile>> UpdateRoleAsync(
        string roleId,
        string name,
        CancellationToken cancellationToken);

    Task<Result> SetRoleActiveAsync(
        string roleId,
        bool isActive,
        CancellationToken cancellationToken);

    Task<Result> DeleteRoleAsync(
        string roleId,
        CancellationToken cancellationToken);

    Task<Result> AssignPermissionAsync(
        string roleId,
        string permissionName,
        CancellationToken cancellationToken);

    Task<Result> RemovePermissionAsync(
        string roleId,
        string permissionName,
        CancellationToken cancellationToken);

    Task<bool> UserHasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<string>> GetPermissionsForUserAsync(
        string userId,
        CancellationToken cancellationToken);
}
