using GCTL.Api.Contracts;
using GCTL.Api.Middleware;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GCTL.Api.Endpoints;

internal static class RoleEndpoints
{
    public static IEndpointRouteBuilder MapRoleEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/roles").WithTags("Roles");

        group.MapGet("/", GetRolesAsync)
            .RequireAuthorization(PermissionPolicyProvider.For("Role.View"))
            .WithName("GetGctlRoles")
            .WithSummary("Search and paginate roles with explicit permissions.")
            .WithDescription("Returns server-side paginated roles and their explicit permission assignments.")
            .Produces<PaginationResponse<RoleResponse>>();

        group.MapGet("/{roleId}", GetRoleAsync)
            .RequireAuthorization(PermissionPolicyProvider.For("Role.View"))
            .WithName("GetGctlRole")
            .WithSummary("Get a role and its explicitly assigned permissions.")
            .WithDescription("Returns role metadata and permissions granted directly to that role.")
            .Produces<RoleResponse>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateRoleAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("Role.Create"))
            .WithName("CreateGctlRole")
            .WithSummary("Create a non-system role.")
            .WithDescription("New roles are active and receive no permissions unless explicitly assigned.")
            .Produces<RoleResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPut("/{roleId}", UpdateRoleAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("Role.Update"))
            .WithName("UpdateGctlRole")
            .WithSummary("Update an unprotected role.")
            .WithDescription("System-protected roles cannot be renamed.")
            .Produces<RoleResponse>()
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{roleId}/active", SetRoleActiveAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("Role.Update"))
            .WithName("SetGctlRoleActive")
            .WithSummary("Activate or deactivate an unprotected role.")
            .WithDescription("Deactivating a role prevents it from contributing permissions.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{roleId}", DeleteRoleAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("Role.Delete"))
            .WithName("DeleteGctlRole")
            .WithSummary("Delete an unused, unprotected role.")
            .WithDescription("System roles and roles assigned to users cannot be deleted.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/{roleId}/permissions", AssignPermissionAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("Role.AssignPermission"))
            .WithName("AssignGctlRolePermission")
            .WithSummary("Explicitly grant a registered permission to a role.")
            .WithDescription("Rejects unregistered permissions, protected-role changes by non-Super-Admins, and self-privilege changes.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group.MapDelete("/{roleId}/permissions/{permissionName}", RemovePermissionAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("Role.AssignPermission"))
            .WithName("RemoveGctlRolePermission")
            .WithSummary("Remove an explicit permission grant from a role.")
            .WithDescription("Removes only the specified explicit grant and prevents self-privilege changes.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        return endpoints;
    }

    private static async Task<Ok<PaginationResponse<RoleResponse>>> GetRolesAsync(
        [AsParameters] PaginationQuery query,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var request = query.ToRequest();
        var page = await service.GetRolesAsync(request, cancellationToken);
        var result = PaginationResponse<RoleResponse>.Create(
            request,
            page.Items.Select(ApiResponseMapper.ToResponse),
            page.TotalRecords);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<RoleResponse>, NotFound>> GetRoleAsync(
        string roleId,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var role = await service.GetRoleAsync(roleId, cancellationToken);
        return role is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(ApiResponseMapper.ToResponse(role));
    }

    private static async Task<Results<Created<RoleResponse>, ProblemHttpResult>> CreateRoleAsync(
        CreateRoleRequest request,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateRoleAsync(request.Name, cancellationToken);
        if (result.IsFailure)
        {
            return ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
        }

        var role = ApiResponseMapper.ToResponse(result.Value ??
            throw new InvalidOperationException("Successful role creation returned no profile."));
        return TypedResults.Created($"/api/roles/{role.Id}", role);
    }

    private static async Task<Results<Ok<RoleResponse>, ProblemHttpResult>> UpdateRoleAsync(
        string roleId,
        UpdateRoleRequest request,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateRoleAsync(roleId, request.Name, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(ApiResponseMapper.ToResponse(result.Value ??
                throw new InvalidOperationException("Successful role update returned no profile.")))
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> SetRoleActiveAsync(
        string roleId,
        SetRoleActiveRequest request,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var result = await service.SetRoleActiveAsync(roleId, request.IsActive, cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> DeleteRoleAsync(
        string roleId,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteRoleAsync(roleId, cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> AssignPermissionAsync(
        string roleId,
        AssignPermissionRequest request,
        HttpContext httpContext,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var actorUserId = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return ApiErrorResults.From(new GCTL.Core.Errors.Error(
                "Authentication.Required",
                "Authentication is required.",
                GCTL.Core.Errors.ErrorCategory.Unauthorized));
        }

        var result = await service.AssignPermissionAsync(
            actorUserId,
            roleId,
            request.PermissionName,
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> RemovePermissionAsync(
        string roleId,
        string permissionName,
        HttpContext httpContext,
        IRoleManagementService service,
        CancellationToken cancellationToken)
    {
        var actorUserId = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return ApiErrorResults.From(new GCTL.Core.Errors.Error(
                "Authentication.Required",
                "Authentication is required.",
                GCTL.Core.Errors.ErrorCategory.Unauthorized));
        }

        var result = await service.RemovePermissionAsync(
            actorUserId,
            roleId,
            permissionName,
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
    }
}
