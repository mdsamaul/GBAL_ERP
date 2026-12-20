using GCTL.Api.Contracts;
using GCTL.Core.Auditing;
using GCTL.Core.Identity;

namespace GCTL.Api.Endpoints;

internal static class ApiResponseMapper
{
    public static UserResponse ToResponse(IdentityUserProfile profile) =>
        new(
            profile.Id,
            profile.UserName,
            profile.Email,
            profile.DisplayName,
            profile.Department,
            profile.JobTitle,
            profile.Status,
            profile.EmailConfirmed,
            profile.CreatedAtUtc,
            profile.UpdatedAtUtc,
            profile.Roles);

    public static AuthenticatedUserResponse ToAuthenticatedResponse(IdentityUserProfile profile) =>
        new(
            profile.Id,
            profile.UserName,
            profile.DisplayName ?? string.Empty,
            profile.Status,
            profile.Roles);

    public static RoleResponse ToResponse(IdentityRoleProfile profile) =>
        new(
            profile.Id,
            profile.Name,
            profile.IsActive,
            profile.IsSystemRole,
            profile.IsProtected,
            profile.Permissions);

    public static AuditEventResponse ToResponse(AuditEventSummary summary) =>
        new(
            summary.Id,
            summary.ActorUserId,
            summary.Action,
            summary.Module,
            summary.EntityName,
            summary.EntityId,
            summary.TimestampUtc,
            summary.CorrelationId,
            summary.IpAddress,
            summary.ChangeMetadata);
}
