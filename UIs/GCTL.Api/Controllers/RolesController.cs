using System.Security.Claims;
using GCTL.Api.Contracts;
using GCTL.Api.Mapping;
using GCTL.Core.Errors;
using GCTL.Core.Pagination;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.Api.Controllers;

[ApiController]
[Route("api/roles")]
[Tags("Roles")]
public sealed class RolesController(IRoleManagementService roleManagementService)
    : ApiControllerBase
{
    [Authorize(Policy = "Permission:Role.View")]
    [HttpGet]
    [EndpointName("GetGctlRoles")]
    [EndpointSummary("Search and paginate roles with explicit permissions.")]
    [EndpointDescription("Returns server-side paginated roles and their explicit permission assignments.")]
    [ProducesResponseType<PaginationResponse<RoleResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginationResponse<RoleResponse>>> GetRoles(
        [FromQuery] PaginationQuery query,
        CancellationToken cancellationToken)
    {
        var request = query.ToRequest();
        var page = await roleManagementService.GetRolesAsync(request, cancellationToken);
        var response = PaginationResponse<RoleResponse>.Create(
            request,
            page.Items.Select(ApiResponseMapper.ToResponse),
            page.TotalRecords);
        return Ok(response);
    }

    [Authorize(Policy = "Permission:Role.View")]
    [HttpGet("{roleId}")]
    [EndpointName("GetGctlRole")]
    [EndpointSummary("Get a role and its explicitly assigned permissions.")]
    [EndpointDescription("Returns role metadata and permissions granted directly to that role.")]
    [ProducesResponseType<RoleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RoleResponse>> GetRole(
        string roleId,
        CancellationToken cancellationToken)
    {
        var role = await roleManagementService.GetRoleAsync(roleId, cancellationToken);
        return role is null
            ? NotFound()
            : Ok(ApiResponseMapper.ToResponse(role));
    }

    [Authorize(Policy = "Permission:Role.Create")]
    [HttpPost]
    [EndpointName("CreateGctlRole")]
    [EndpointSummary("Create a non-system role.")]
    [EndpointDescription("New roles are active and receive no permissions unless explicitly assigned.")]
    [ProducesResponseType<RoleResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RoleResponse>> CreateRole(
        CreateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await roleManagementService.CreateRoleAsync(request.Name, cancellationToken);
        if (result.IsFailure)
        {
            return FromError(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
        }

        var role = ApiResponseMapper.ToResponse(result.Value ??
            throw new InvalidOperationException("Successful role creation returned no profile."));
        return CreatedAtAction(nameof(GetRole), new { roleId = role.Id }, role);
    }

    [Authorize(Policy = "Permission:Role.Update")]
    [HttpPut("{roleId}")]
    [EndpointName("UpdateGctlRole")]
    [EndpointSummary("Update an unprotected role.")]
    [EndpointDescription("System-protected roles cannot be renamed.")]
    [ProducesResponseType<RoleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RoleResponse>> UpdateRole(
        string roleId,
        UpdateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var result = await roleManagementService.UpdateRoleAsync(
            roleId,
            request.Name,
            cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponseMapper.ToResponse(result.Value ??
                throw new InvalidOperationException("Successful role update returned no profile.")))
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed role update result has no error."));
    }

    [Authorize(Policy = "Permission:Role.Update")]
    [HttpPut("{roleId}/active")]
    [EndpointName("SetGctlRoleActive")]
    [EndpointSummary("Activate or deactivate an unprotected role.")]
    [EndpointDescription("Deactivating a role prevents it from contributing permissions.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetRoleActive(
        string roleId,
        SetRoleActiveRequest request,
        CancellationToken cancellationToken)
    {
        var result = await roleManagementService.SetRoleActiveAsync(
            roleId,
            request.IsActive,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed role activation result has no error."));
    }

    [Authorize(Policy = "Permission:Role.Delete")]
    [HttpDelete("{roleId}")]
    [EndpointName("DeleteGctlRole")]
    [EndpointSummary("Delete an unused, unprotected role.")]
    [EndpointDescription("System roles and roles assigned to users cannot be deleted.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteRole(
        string roleId,
        CancellationToken cancellationToken)
    {
        var result = await roleManagementService.DeleteRoleAsync(roleId, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed role deletion result has no error."));
    }

    [Authorize(Policy = "Permission:Role.AssignPermission")]
    [HttpPost("{roleId}/permissions")]
    [EndpointName("AssignGctlRolePermission")]
    [EndpointSummary("Explicitly grant a registered permission to a role.")]
    [EndpointDescription("Rejects unregistered permissions, protected-role changes by non-Super-Admins, and self-privilege changes.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AssignPermission(
        string roleId,
        AssignPermissionRequest request,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return FromError(new Error(
                "Authentication.Required",
                "Authentication is required.",
                ErrorCategory.Unauthorized));
        }

        var result = await roleManagementService.AssignPermissionAsync(
            actorUserId,
            roleId,
            request.PermissionName,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed permission assignment result has no error."));
    }

    [Authorize(Policy = "Permission:Role.AssignPermission")]
    [HttpDelete("{roleId}/permissions/{permissionName}")]
    [EndpointName("RemoveGctlRolePermission")]
    [EndpointSummary("Remove an explicit permission grant from a role.")]
    [EndpointDescription("Removes only the specified explicit grant and prevents self-privilege changes.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> RemovePermission(
        string roleId,
        string permissionName,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return FromError(new Error(
                "Authentication.Required",
                "Authentication is required.",
                ErrorCategory.Unauthorized));
        }

        var result = await roleManagementService.RemovePermissionAsync(
            actorUserId,
            roleId,
            permissionName,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed permission removal result has no error."));
    }
}
