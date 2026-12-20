using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

public interface IRoleManagementService
{
    Task<PaginationResponse<IdentityRoleProfile>> GetRolesAsync(
        PaginationRequest request,
        CancellationToken cancellationToken);

    Task<IdentityRoleProfile?> GetRoleAsync(string roleId, CancellationToken cancellationToken);

    Task<Result<IdentityRoleProfile>> CreateRoleAsync(string name, CancellationToken cancellationToken);

    Task<Result<IdentityRoleProfile>> UpdateRoleAsync(
        string roleId,
        string name,
        CancellationToken cancellationToken);

    Task<Result> SetRoleActiveAsync(
        string roleId,
        bool isActive,
        CancellationToken cancellationToken);

    Task<Result> DeleteRoleAsync(string roleId, CancellationToken cancellationToken);

    Task<Result> AssignPermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken);

    Task<Result> RemovePermissionAsync(
        string actorUserId,
        string roleId,
        string permissionName,
        CancellationToken cancellationToken);
}
