using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Core.Results;
using GCTL.Data.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace GCTL.Data.Identity;

internal sealed class IdentityManagementStore(
    ApplicationDbContext dbContext,
    UserManager<GCTLUser> userManager,
    RoleManager<GCTLRole> roleManager)
    : IIdentityManagementStore
{
    public async Task<IdentityUserStatistics> GetUserStatisticsAsync(
        CancellationToken cancellationToken)
    {
        var counts = await dbContext.Users
            .AsNoTracking()
            .GroupBy(user => user.Status)
            .Select(group => new { Status = group.Key, Count = group.LongCount() })
            .ToDictionaryAsync(item => item.Status, item => item.Count, cancellationToken);

        var active = counts.GetValueOrDefault(UserAccountStatus.Active);
        var inactive = counts.GetValueOrDefault(UserAccountStatus.Inactive);
        var pending = counts.GetValueOrDefault(UserAccountStatus.PendingActivation);
        return new IdentityUserStatistics(counts.Values.Sum(), active, inactive, pending);
    }

    public async Task<PaginationResponse<IdentityUserProfile>> GetUsersAsync(
        PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var users = dbContext.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm;
            users = users.Where(user =>
                (user.UserName != null && user.UserName.Contains(search)) ||
                (user.Email != null && user.Email.Contains(search)) ||
                (user.DisplayName != null && user.DisplayName.Contains(search)));
        }

        var total = await users.LongCountAsync(cancellationToken);
        users = request.SortColumn?.ToLowerInvariant() switch
        {
            "email" => request.SortOrder == "asc"
                ? users.OrderBy(user => user.Email)
                : users.OrderByDescending(user => user.Email),
            "createdatutc" => request.SortOrder == "asc"
                ? users.OrderBy(user => user.CreatedAtUtc)
                : users.OrderByDescending(user => user.CreatedAtUtc),
            _ => request.SortOrder == "asc"
                ? users.OrderBy(user => user.UserName)
                : users.OrderByDescending(user => user.UserName)
        };

        var pageUsers = await users
            .Skip(request.Offset)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);
        var userIds = pageUsers.Select(user => user.Id).ToArray();
        var roleAssignments = await (
                from userRole in dbContext.UserRoles.AsNoTracking()
                join role in dbContext.Roles.AsNoTracking() on userRole.RoleId equals role.Id
                where userIds.Contains(userRole.UserId)
                select new { userRole.UserId, RoleName = role.Name })
            .ToListAsync(cancellationToken);
        var rolesByUser = roleAssignments
            .GroupBy(assignment => assignment.UserId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<string>)Array.AsReadOnly(
                    group.Select(assignment => assignment.RoleName ?? string.Empty)
                        .Order(StringComparer.OrdinalIgnoreCase)
                        .ToArray()));

        var profiles = pageUsers.Select(user =>
            ToProfile(user, rolesByUser.GetValueOrDefault(user.Id, Array.Empty<string>())));
        return PaginationResponse<IdentityUserProfile>.Create(request, profiles, total);
    }

    public async Task<IdentityUserProfile?> GetUserAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        var roles = await userManager.GetRolesAsync(user);
        return ToProfile(user, roles);
    }

    public async Task<IdentityUserProfile?> GetUserByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByEmailAsync(email);
        return user is null
            ? null
            : await IdentityProfileMapper.ToProfileAsync(user, userManager);
    }

    public async Task<Result<IdentityUserProfile>> CreateUserAsync(
        NewIdentityUser user,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var entity = new GCTLUser
        {
            UserName = user.UserName.Trim(),
            Email = user.Email.Trim(),
            DisplayName = user.DisplayName.Trim(),
            Department = NormalizeOptional(user.Department),
            JobTitle = NormalizeOptional(user.JobTitle),
            Status = UserAccountStatus.PendingActivation,
            EmailConfirmed = false
        };

        var result = await userManager.CreateAsync(entity, user.Password);
        if (!result.Succeeded)
        {
            return Result<IdentityUserProfile>.Failure(ToError(result));
        }

        return Result<IdentityUserProfile>.Success(ToProfile(entity, Array.Empty<string>()));
    }

    public async Task<Result<IdentityUserProfile>> UpdateUserAsync(
        string userId,
        UpdateIdentityUser update,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return NotFound<IdentityUserProfile>("User.NotFound", "The user was not found.");
        }

        user.DisplayName = update.DisplayName.Trim();
        user.Department = NormalizeOptional(update.Department);
        user.JobTitle = NormalizeOptional(update.JobTitle);
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Result<IdentityUserProfile>.Failure(ToError(result));
        }

        return Result<IdentityUserProfile>.Success(
            await IdentityProfileMapper.ToProfileAsync(user, userManager));
    }

    public async Task<Result> DeleteUserAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var transaction = await BeginProtectionTransactionAsync(cancellationToken);
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.Failure(new Error(
                "User.NotFound",
                "The user was not found.",
                ErrorCategory.NotFound));
        }

        if (await IsLastActiveSuperAdminAsync(user, cancellationToken))
        {
            return Result.Failure(new Error(
                "User.LastSuperAdmin",
                "The last active Super Admin account cannot be deleted.",
                ErrorCategory.Conflict));
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            return Result.Failure(ToError(result));
        }

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(
        string userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.Failure(new Error(
                "User.NotFound",
                "The user was not found.",
                ErrorCategory.NotFound));
        }

        if (user.Status != UserAccountStatus.Active || !user.EmailConfirmed)
        {
            return Result.Failure(new Error(
                "User.AccountUnavailable",
                "The account is unavailable for password changes.",
                ErrorCategory.Forbidden));
        }

        var result = await userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        return result.Succeeded ? Result.Success() : Result.Failure(ToError(result));
    }

    public async Task<Result> SetUserStatusAsync(
        string userId,
        UserAccountStatus status,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var transaction = await BeginProtectionTransactionAsync(cancellationToken);
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.Failure(new Error(
                "User.NotFound",
                "The user was not found.",
                ErrorCategory.NotFound));
        }

        if (status != UserAccountStatus.Active &&
            await IsLastActiveSuperAdminAsync(user, cancellationToken))
        {
            return Result.Failure(new Error(
                "User.LastSuperAdmin",
                "The last active Super Admin account cannot be deactivated.",
                ErrorCategory.Conflict));
        }

        user.Status = status;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return Result.Failure(ToError(result));
        }

        var stampResult = await userManager.UpdateSecurityStampAsync(user);
        if (!stampResult.Succeeded)
        {
            return Result.Failure(ToError(stampResult));
        }

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return Result.Success();
    }

    public async Task<Result> AssignRoleAsync(
        string userId,
        string roleId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        var role = await roleManager.FindByIdAsync(roleId);
        if (user is null || role is null)
        {
            return Result.Failure(new Error(
                "Identity.UserOrRoleNotFound",
                "The user or role was not found.",
                ErrorCategory.NotFound));
        }

        if (!role.IsActive)
        {
            return Result.Failure(new Error(
                "Role.Inactive",
                "An inactive role cannot be assigned.",
                ErrorCategory.Conflict));
        }

        if (await userManager.IsInRoleAsync(user, role.Name!))
        {
            return Result.Success();
        }

        var result = await userManager.AddToRoleAsync(user, role.Name!);
        if (!result.Succeeded)
        {
            return Result.Failure(ToError(result));
        }

        var stampResult = await userManager.UpdateSecurityStampAsync(user);
        return stampResult.Succeeded ? Result.Success() : Result.Failure(ToError(stampResult));
    }

    public async Task<Result> RemoveRoleAsync(
        string userId,
        string roleId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var transaction = await BeginProtectionTransactionAsync(cancellationToken);
        var user = await userManager.FindByIdAsync(userId);
        var role = await roleManager.FindByIdAsync(roleId);
        if (user is null || role is null)
        {
            return Result.Failure(new Error(
                "Identity.UserOrRoleNotFound",
                "The user or role was not found.",
                ErrorCategory.NotFound));
        }

        if (role.Name == IdentitySystemRoles.SuperAdmin &&
            await IsLastActiveSuperAdminAsync(user, cancellationToken))
        {
            return Result.Failure(new Error(
                "User.LastSuperAdmin",
                "The last active Super Admin role assignment cannot be removed.",
                ErrorCategory.Conflict));
        }

        var result = await userManager.RemoveFromRoleAsync(user, role.Name!);
        if (!result.Succeeded)
        {
            return Result.Failure(ToError(result));
        }

        var stampResult = await userManager.UpdateSecurityStampAsync(user);
        if (!stampResult.Succeeded)
        {
            return Result.Failure(ToError(stampResult));
        }

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return Result.Success();
    }

    public async Task<bool> UserHasRoleAsync(
        string userId,
        string roleName,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        return user is not null && await userManager.IsInRoleAsync(user, roleName);
    }

    public Task<int> CountActiveUsersInRoleAsync(
        string roleName,
        CancellationToken cancellationToken) =>
        (from user in dbContext.Users
         join userRole in dbContext.UserRoles on user.Id equals userRole.UserId
         join role in dbContext.Roles on userRole.RoleId equals role.Id
         where role.Name == roleName && user.Status == UserAccountStatus.Active
         select user.Id)
        .Distinct()
        .CountAsync(cancellationToken);

    public async Task<PaginationResponse<IdentityRoleProfile>> GetRolesAsync(
        PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var roles = dbContext.Roles.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            roles = roles.Where(role => role.Name != null && role.Name.Contains(request.SearchTerm));
        }

        var total = await roles.LongCountAsync(cancellationToken);
        roles = request.SortOrder == "asc"
            ? roles.OrderBy(role => role.Name)
            : roles.OrderByDescending(role => role.Name);
        var pageRoles = await roles
            .Skip(request.Offset)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);
        var roleIds = pageRoles.Select(role => role.Id).ToArray();
        var permissionAssignments = await dbContext.RolePermissions
            .AsNoTracking()
            .Where(assignment => roleIds.Contains(assignment.RoleId))
            .OrderBy(assignment => assignment.PermissionName)
            .ToListAsync(cancellationToken);
        var permissionsByRole = permissionAssignments
            .GroupBy(assignment => assignment.RoleId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<string>)Array.AsReadOnly(
                    group.Select(assignment => assignment.PermissionName).ToArray()));

        var profiles = pageRoles.Select(role => ToProfile(
            role,
            permissionsByRole.GetValueOrDefault(role.Id, Array.Empty<string>())));
        return PaginationResponse<IdentityRoleProfile>.Create(request, profiles, total);
    }

    public async Task<IdentityRoleProfile?> GetRoleAsync(
        string roleId,
        CancellationToken cancellationToken)
    {
        var role = await dbContext.Roles.AsNoTracking()
            .SingleOrDefaultAsync(candidate => candidate.Id == roleId, cancellationToken);
        if (role is null)
        {
            return null;
        }

        var permissions = await dbContext.RolePermissions.AsNoTracking()
            .Where(assignment => assignment.RoleId == roleId)
            .OrderBy(assignment => assignment.PermissionName)
            .Select(assignment => assignment.PermissionName)
            .ToListAsync(cancellationToken);
        return ToProfile(role, permissions);
    }

    public async Task<Result<IdentityRoleProfile>> CreateRoleAsync(
        string name,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var role = new GCTLRole
        {
            Name = name.Trim(),
            IsActive = true
        };
        var result = await roleManager.CreateAsync(role);
        if (!result.Succeeded)
        {
            return Result<IdentityRoleProfile>.Failure(ToError(result));
        }

        return Result<IdentityRoleProfile>.Success(ToProfile(role, Array.Empty<string>()));
    }

    public async Task<Result<IdentityRoleProfile>> UpdateRoleAsync(
        string roleId,
        string name,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            return NotFound<IdentityRoleProfile>("Role.NotFound", "The role was not found.");
        }

        if (role.IsProtected)
        {
            return Conflict<IdentityRoleProfile>("Role.Protected", "A protected system role cannot be renamed.");
        }

        role.Name = name.Trim();
        var result = await roleManager.UpdateAsync(role);
        if (!result.Succeeded)
        {
            return Result<IdentityRoleProfile>.Failure(ToError(result));
        }

        return Result<IdentityRoleProfile>.Success(await GetRoleAsync(role.Id, cancellationToken) ?? ToProfile(role, []));
    }

    public async Task<Result> SetRoleActiveAsync(
        string roleId,
        bool isActive,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            return Result.Failure(new Error("Role.NotFound", "The role was not found.", ErrorCategory.NotFound));
        }

        if (!isActive && role.IsProtected)
        {
            return Result.Failure(new Error(
                "Role.Protected",
                "A protected system role cannot be deactivated.",
                ErrorCategory.Conflict));
        }

        role.IsActive = isActive;
        var result = await roleManager.UpdateAsync(role);
        return result.Succeeded ? Result.Success() : Result.Failure(ToError(result));
    }

    public async Task<Result> DeleteRoleAsync(
        string roleId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null)
        {
            return Result.Failure(new Error("Role.NotFound", "The role was not found.", ErrorCategory.NotFound));
        }

        if (role.IsProtected || role.IsSystemRole)
        {
            return Result.Failure(new Error(
                "Role.Protected",
                "A system role cannot be deleted.",
                ErrorCategory.Conflict));
        }

        if (await dbContext.UserRoles.AnyAsync(userRole => userRole.RoleId == roleId, cancellationToken))
        {
            return Result.Failure(new Error(
                "Role.InUse",
                "A role assigned to users cannot be deleted.",
                ErrorCategory.Conflict));
        }

        var result = await roleManager.DeleteAsync(role);
        return result.Succeeded ? Result.Success() : Result.Failure(ToError(result));
    }

    public async Task<Result> AssignPermissionAsync(
        string roleId,
        string permissionName,
        CancellationToken cancellationToken)
    {
        var roleExists = await dbContext.Roles.AnyAsync(role => role.Id == roleId, cancellationToken);
        var permissionExists = await dbContext.Permissions
            .AnyAsync(permission => permission.Name == permissionName, cancellationToken);
        if (!roleExists || !permissionExists)
        {
            return Result.Failure(new Error(
                "RoleOrPermission.NotFound",
                "The role or permission was not found.",
                ErrorCategory.NotFound));
        }

        if (await dbContext.RolePermissions.AnyAsync(
                assignment => assignment.RoleId == roleId &&
                    assignment.PermissionName == permissionName,
                cancellationToken))
        {
            return Result.Success();
        }

        dbContext.RolePermissions.Add(new RolePermission
        {
            RoleId = roleId,
            PermissionName = permissionName
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> RemovePermissionAsync(
        string roleId,
        string permissionName,
        CancellationToken cancellationToken)
    {
        var assignment = await dbContext.RolePermissions.SingleOrDefaultAsync(
            candidate => candidate.RoleId == roleId &&
                candidate.PermissionName == permissionName,
            cancellationToken);
        if (assignment is null)
        {
            return Result.Success();
        }

        dbContext.RolePermissions.Remove(assignment);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public Task<bool> UserHasPermissionAsync(
        string userId,
        string permissionName,
        CancellationToken cancellationToken) =>
        UserPermissions(userId).AnyAsync(
            permission => permission.Name == permissionName,
            cancellationToken);

    public async Task<IReadOnlyCollection<string>> GetPermissionsForUserAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var permissions = await UserPermissions(userId)
            .Select(permission => permission.Name)
            .Distinct()
            .OrderBy(name => name)
            .ToArrayAsync(cancellationToken);
        return Array.AsReadOnly(permissions);
    }

    private IQueryable<PermissionEntity> UserPermissions(string userId) =>
        from userRole in dbContext.UserRoles.AsNoTracking()
        join role in dbContext.Roles.AsNoTracking() on userRole.RoleId equals role.Id
        join rolePermission in dbContext.RolePermissions.AsNoTracking() on role.Id equals rolePermission.RoleId
        join permission in dbContext.Permissions.AsNoTracking() on rolePermission.PermissionName equals permission.Name
        join user in dbContext.Users.AsNoTracking() on userRole.UserId equals user.Id
        where userRole.UserId == userId &&
            user.Status == UserAccountStatus.Active &&
            role.IsActive
        select permission;

    private static IdentityUserProfile ToProfile(
        GCTLUser user,
        IEnumerable<string> roles) =>
        new(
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

    private static IdentityRoleProfile ToProfile(
        GCTLRole role,
        IEnumerable<string> permissions) =>
        new(
            role.Id,
            role.Name ?? string.Empty,
            role.IsActive,
            role.IsSystemRole,
            role.IsProtected,
            Array.AsReadOnly(permissions.Order(StringComparer.Ordinal).ToArray()));

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<bool> IsLastActiveSuperAdminAsync(
        GCTLUser user,
        CancellationToken cancellationToken) =>
        user.Status == UserAccountStatus.Active &&
        await userManager.IsInRoleAsync(user, IdentitySystemRoles.SuperAdmin) &&
        await CountActiveUsersInRoleAsync(
            IdentitySystemRoles.SuperAdmin,
            cancellationToken) <= 1;

    private Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction?>
        BeginProtectionTransactionAsync(CancellationToken cancellationToken) =>
        dbContext.Database.IsRelational()
            ? BeginSerializableTransactionAsync(cancellationToken)
            : Task.FromResult<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction?>(null);

    private async Task<Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction?>
        BeginSerializableTransactionAsync(CancellationToken cancellationToken) =>
        await dbContext.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

    private static Error ToError(IdentityResult result)
    {
        var identityError = result.Errors.FirstOrDefault();
        return identityError is null
            ? new Error("Identity.OperationFailed", "The identity operation could not be completed.")
            : new Error(
                $"Identity.{identityError.Code}",
                identityError.Description,
                ErrorCategory.Validation);
    }

    private static Result<T> NotFound<T>(string code, string message) =>
        Result<T>.Failure(new Error(code, message, ErrorCategory.NotFound));

    private static Result<T> Conflict<T>(string code, string message) =>
        Result<T>.Failure(new Error(code, message, ErrorCategory.Conflict));
}
