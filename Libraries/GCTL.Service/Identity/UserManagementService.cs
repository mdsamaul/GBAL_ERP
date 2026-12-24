using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

internal sealed class UserManagementService(IIdentityManagementStore store)
    : IUserManagementService
{
    public Task<IdentityUserStatistics> GetUserStatisticsAsync(CancellationToken cancellationToken) =>
        store.GetUserStatisticsAsync(cancellationToken);

    public Task<PaginationResponse<IdentityUserProfile>> GetUsersAsync(
        PaginationRequest request,
        CancellationToken cancellationToken) =>
        store.GetUsersAsync(request, cancellationToken);

    public Task<IdentityUserProfile?> GetUserAsync(
        string userId,
        CancellationToken cancellationToken) =>
        store.GetUserAsync(userId, cancellationToken);

    public Task<IdentityUserProfile?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken) =>
        store.GetUserByEmailAsync(email, cancellationToken);

    public Task<Result<IdentityUserProfile>> CreateUserAsync(
        NewIdentityUser user,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.UserName) ||
            string.IsNullOrWhiteSpace(user.Email) ||
            string.IsNullOrWhiteSpace(user.DisplayName) ||
            string.IsNullOrWhiteSpace(user.Password))
        {
            return Task.FromResult(Result<IdentityUserProfile>.Failure(new Error(
                "User.Invalid",
                "Username, email, display name, and password are required.",
                ErrorCategory.Validation)));
        }

        return store.CreateUserAsync(user, cancellationToken);
    }

    public Task<Result<IdentityUserProfile>> UpdateUserAsync(
        string userId,
        UpdateIdentityUser update,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(update.DisplayName))
        {
            return Task.FromResult(Result<IdentityUserProfile>.Failure(new Error(
                "User.DisplayNameRequired",
                "Display name is required.",
                ErrorCategory.Validation)));
        }

        return store.UpdateUserAsync(userId, update, cancellationToken);
    }

    public async Task<Result> SetUserStatusAsync(
        string actorUserId,
        string userId,
        UserAccountStatus status,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(status))
        {
            return ForbiddenOrInvalidStatus();
        }

        if (actorUserId == userId)
        {
            return Forbidden("User.SelfStatusChange", "Users cannot change their own account status.");
        }

        if (status != UserAccountStatus.Active &&
            await WouldRemoveLastSuperAdminAsync(userId, cancellationToken))
        {
            return Conflict(
                "User.LastSuperAdmin",
                "The last active Super Admin account cannot be deactivated.");
        }

        return await store.SetUserStatusAsync(userId, status, cancellationToken);
    }

    public async Task<Result> DeleteUserAsync(
        string actorUserId,
        string userId,
        CancellationToken cancellationToken)
    {
        if (actorUserId == userId)
        {
            return Forbidden("User.SelfDelete", "Users cannot delete their own account.");
        }

        if (await WouldRemoveLastSuperAdminAsync(userId, cancellationToken))
        {
            return Conflict("User.LastSuperAdmin", "The last active Super Admin account cannot be deleted.");
        }

        return await store.DeleteUserAsync(userId, cancellationToken);
    }

    public async Task<Result> ChangePasswordAsync(
        string actorUserId,
        string userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken)
    {
        if (actorUserId != userId)
        {
            return Forbidden("User.PasswordChangeForbidden", "Users can change only their own password.");
        }

        if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
        {
            return Result.Failure(new Error(
                "User.PasswordRequired",
                "Current and new passwords are required.",
                ErrorCategory.Validation));
        }

        return await store.ChangePasswordAsync(
            userId,
            currentPassword,
            newPassword,
            cancellationToken);
    }

    public async Task<Result> AssignRoleAsync(
        string actorUserId,
        string userId,
        string roleId,
        CancellationToken cancellationToken)
    {
        if (actorUserId == userId)
        {
            return Forbidden("User.SelfRoleChange", "Users cannot assign roles to themselves.");
        }

        var role = await store.GetRoleAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound("Role.NotFound", "The role was not found.");
        }

        if (role.IsProtected &&
            !await store.UserHasRoleAsync(actorUserId, IdentitySystemRoles.SuperAdmin, cancellationToken))
        {
            return Forbidden("Role.ProtectedAssignment", "Only a Super Admin can assign a protected role.");
        }

        return await store.AssignRoleAsync(userId, roleId, cancellationToken);
    }

    public async Task<Result> RemoveRoleAsync(
        string actorUserId,
        string userId,
        string roleId,
        CancellationToken cancellationToken)
    {
        if (actorUserId == userId)
        {
            return Forbidden("User.SelfRoleChange", "Users cannot change their own role assignments.");
        }

        var role = await store.GetRoleAsync(roleId, cancellationToken);
        if (role is null)
        {
            return NotFound("Role.NotFound", "The role was not found.");
        }

        if (role.Name == IdentitySystemRoles.SuperAdmin &&
            await store.UserHasRoleAsync(userId, IdentitySystemRoles.SuperAdmin, cancellationToken) &&
            await store.CountActiveUsersInRoleAsync(
                IdentitySystemRoles.SuperAdmin,
                cancellationToken) <= 1 &&
            await IsActiveUserAsync(userId, cancellationToken))
        {
            return Conflict(
                "User.LastSuperAdmin",
                "The last active Super Admin role assignment cannot be removed.");
        }

        return await store.RemoveRoleAsync(userId, roleId, cancellationToken);
    }

    private async Task<bool> WouldRemoveLastSuperAdminAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var user = await store.GetUserAsync(userId, cancellationToken);
        return user is { Status: UserAccountStatus.Active } &&
            await store.UserHasRoleAsync(userId, IdentitySystemRoles.SuperAdmin, cancellationToken) &&
            await store.CountActiveUsersInRoleAsync(IdentitySystemRoles.SuperAdmin, cancellationToken) <= 1;
    }

    private async Task<bool> IsActiveUserAsync(string userId, CancellationToken cancellationToken) =>
        (await store.GetUserAsync(userId, cancellationToken))?.Status == UserAccountStatus.Active;

    private static Result ForbiddenOrInvalidStatus() =>
        Result.Failure(new Error(
            "User.InvalidStatus",
            "The requested account status is invalid.",
            ErrorCategory.Validation));

    private static Result Forbidden(string code, string message) =>
        Result.Failure(new Error(code, message, ErrorCategory.Forbidden));

    private static Result Conflict(string code, string message) =>
        Result.Failure(new Error(code, message, ErrorCategory.Conflict));

    private static Result NotFound(string code, string message) =>
        Result.Failure(new Error(code, message, ErrorCategory.NotFound));
}
