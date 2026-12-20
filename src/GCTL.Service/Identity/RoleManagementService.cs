using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

internal sealed class RoleManagementService(
    IIdentityManagementStore store,
    IPermissionCatalog permissionCatalog)
    : IRoleManagementService
{
    public Task<PaginationResponse<IdentityRoleProfile>> GetRolesAsync(
        PaginationRequest request,
        CancellationToken cancellationToken) =>
        store.GetRolesAsync(request, cancellationToken);

    public Task<IdentityRoleProfile?> GetRoleAsync(
        string roleId,
        CancellationToken cancellationToken) =>
        store.GetRoleAsync(roleId, cancellationToken);

    public Task<Result<IdentityRoleProfile>> CreateRoleAsync(
        string name,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
        {
            return Task.FromResult(Result<IdentityRoleProfile>.Failure(new Error(
                "Role.InvalidName",
                "Role name must contain between 1 and 100 characters.",
                ErrorCategory.Validation)));
        }

        return store.CreateRoleAsync(name, cancellationToken);
    }

    public Task<Result<IdentityRoleProfile>> UpdateRoleAsync(
        string roleId,
        string name,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
        {
            return Task.FromResult(Result<IdentityRoleProfile>.Failure(new Error(
                "Role.InvalidName",
                "Role name must contain between 1 and 100 characters.",
                ErrorCategory.Validation)));
        }

        return store.UpdateRoleAsync(roleId, name, cancellationToken);
    }

    public Task<Result> SetRoleActiveAsync(
        string roleId,
        bool isActive,
        CancellationToken cancellationToken) =>
        store.SetRoleActiveAsync(roleId, isActive, cancellationToken);

    public Task<Result> DeleteRoleAsync(string roleId, CancellationToken cancellationToken) =>
        store.DeleteRoleAsync(roleId, cancellationToken);

    public async Task<Result> AssignPermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken)
    {
        if (permissionCatalog.Find(permissionName) is null)
        {
            return NotFound("Permission.NotFound", "The permission is not registered.");
        }

        var role = await store.GetRoleAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound("Role.NotFound", "The role was not found.");
        }

        if (role.IsProtected &&
            !await store.UserHasRoleAsync(actorUserId, IdentitySystemRoles.SuperAdmin, cancellationToken))
        {
            return Forbidden("Role.ProtectedPermissions", "Only a Super Admin can change protected role permissions.");
        }

        if (await store.UserHasRoleAsync(actorUserId, role.Name, cancellationToken))
        {
            return Forbidden("Role.SelfPrivilegeChange", "Users cannot change permissions for a role they hold.");
        }

        return await store.AssignPermissionAsync(roleId, permissionName, cancellationToken);
    }

    public async Task<Result> RemovePermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken)
    {
        if (permissionCatalog.Find(permissionName) is null)
        {
            return NotFound("Permission.NotFound", "The permission is not registered.");
        }

        var role = await store.GetRoleAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound("Role.NotFound", "The role was not found.");
        }

        if (role.IsProtected &&
            !await store.UserHasRoleAsync(actorUserId, IdentitySystemRoles.SuperAdmin, cancellationToken))
        {
            return Forbidden("Role.ProtectedPermissions", "Only a Super Admin can change protected role permissions.");
        }

        if (await store.UserHasRoleAsync(actorUserId, role.Name, cancellationToken))
        {
            return Forbidden("Role.SelfPrivilegeChange", "Users cannot change permissions for a role they hold.");
        }

        return await store.RemovePermissionAsync(roleId, permissionName, cancellationToken);
    }

    private static Result Forbidden(string code, string message) =>
        Result.Failure(new Error(code, message, ErrorCategory.Forbidden));

    private static Result NotFound(string code, string message) =>
        Result.Failure(new Error(code, message, ErrorCategory.NotFound));
}
