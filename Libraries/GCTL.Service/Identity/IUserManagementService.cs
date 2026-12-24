using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

public interface IUserManagementService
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

    Task<Result> SetUserStatusAsync(
        string actorUserId,
        string userId,
        UserAccountStatus status,
        CancellationToken cancellationToken);

    Task<Result> DeleteUserAsync(
        string actorUserId,
        string userId,
        CancellationToken cancellationToken);

    Task<Result> ChangePasswordAsync(
        string actorUserId,
        string userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken);

    Task<Result> AssignRoleAsync(
        string actorUserId,
        string userId,
        string roleId,
        CancellationToken cancellationToken);

    Task<Result> RemoveRoleAsync(
        string actorUserId,
        string userId,
        string roleId,
        CancellationToken cancellationToken);
}
