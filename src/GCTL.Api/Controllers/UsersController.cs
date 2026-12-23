using System.Security.Claims;
using GCTL.Api.Contracts;
using GCTL.Api.Mapping;
using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.Api.Controllers;

[ApiController]
[Route("api/users")]
[Tags("Users")]
public sealed class UsersController(
    IUserManagementService userManagementService,
    IAccountEmailService accountEmailService)
    : ApiControllerBase
{
    [Authorize(Policy = "Permission:User.View")]
    [HttpGet]
    [EndpointName("GetGctlUsers")]
    [EndpointSummary("Search and paginate user accounts.")]
    [EndpointDescription("Applies server-side search, sorting, and bounded pagination.")]
    [ProducesResponseType<PaginationResponse<UserResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PaginationResponse<UserResponse>>> GetUsers(
        [FromQuery] PaginationQuery query,
        CancellationToken cancellationToken)
    {
        var request = query.ToRequest();
        var page = await userManagementService.GetUsersAsync(request, cancellationToken);
        var response = PaginationResponse<UserResponse>.Create(
            request,
            page.Items.Select(ApiResponseMapper.ToResponse),
            page.TotalRecords);
        return Ok(response);
    }

    [Authorize(Policy = "Permission:User.View")]
    [HttpGet("{userId}")]
    [EndpointName("GetGctlUser")]
    [EndpointSummary("Get a safe user profile.")]
    [EndpointDescription("Does not expose password hashes, security stamps, or other sensitive Identity fields.")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetUser(
        string userId,
        CancellationToken cancellationToken)
    {
        var user = await userManagementService.GetUserAsync(userId, cancellationToken);
        return user is null
            ? NotFound()
            : Ok(ApiResponseMapper.ToResponse(user));
    }

    [Authorize(Policy = "Permission:User.Create")]
    [HttpPost]
    [EndpointName("CreateGctlUser")]
    [EndpointSummary("Create a user using the ASP.NET Core Identity password hasher.")]
    [EndpointDescription("New users start pending activation and email confirmation; no role is assigned automatically. The response includes X-GCTL-Confirmation-Email: sent or not-sent.")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<UserResponse>> CreateUser(
        CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await userManagementService.CreateUserAsync(
            new NewIdentityUser(
                request.UserName,
                request.Email,
                request.DisplayName,
                request.Department,
                request.JobTitle,
                request.Password),
            cancellationToken);
        if (result.IsFailure)
        {
            return FromError(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
        }

        var user = ApiResponseMapper.ToResponse(result.Value ??
            throw new InvalidOperationException("Successful user creation returned no profile."));
        var delivery = await accountEmailService.SendConfirmationEmailAsync(user.Id, cancellationToken);
        Response.Headers["X-GCTL-Confirmation-Email"] = delivery.IsSuccess ? "sent" : "not-sent";
        return CreatedAtAction(nameof(GetUser), new { userId = user.Id }, user);
    }

    [Authorize(Policy = "Permission:User.Update")]
    [HttpPost("{userId}/confirmation-email")]
    [EndpointName("SendGctlUserConfirmationEmail")]
    [EndpointSummary("Send or resend a confirmation email to a user.")]
    [EndpointDescription("The Identity confirmation token is delivered by email and is never returned by the API.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendConfirmationEmail(
        string userId,
        CancellationToken cancellationToken)
    {
        var result = await accountEmailService.SendConfirmationEmailAsync(userId, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed confirmation delivery returned no error."));
    }

    [Authorize(Policy = "Permission:User.Update")]
    [HttpPut("{userId}")]
    [EndpointName("UpdateGctlUser")]
    [EndpointSummary("Update a user's profile.")]
    [EndpointDescription("Updates display name, department, and job title without exposing Identity internals.")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> UpdateUser(
        string userId,
        UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await userManagementService.UpdateUserAsync(
            userId,
            new UpdateIdentityUser(request.DisplayName, request.Department, request.JobTitle),
            cancellationToken);
        return result.IsSuccess
            ? Ok(ApiResponseMapper.ToResponse(result.Value ??
                throw new InvalidOperationException("Successful user update returned no profile.")))
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
    }

    [Authorize(Policy = "Permission:User.Update")]
    [HttpPut("{userId}/status")]
    [EndpointName("SetGctlUserStatus")]
    [EndpointSummary("Activate, deactivate, or keep a user pending activation.")]
    [EndpointDescription("Prevents self-status changes and protects the final active Super Admin.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SetUserStatus(
        string userId,
        SetUserStatusRequest request,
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

        var result = await userManagementService.SetUserStatusAsync(
            actorUserId,
            userId,
            request.Status,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed status update result has no error."));
    }

    [Authorize(Policy = "Permission:User.Delete")]
    [HttpDelete("{userId}")]
    [EndpointName("DeleteGctlUser")]
    [EndpointSummary("Delete a user account while preserving append-only audit events.")]
    [EndpointDescription("Prevents self-deletion and deletion of the final active Super Admin.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteUser(
        string userId,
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

        var result = await userManagementService.DeleteUserAsync(
            actorUserId,
            userId,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed user deletion result has no error."));
    }

    [Authorize(Policy = "Permission:User.AssignRole")]
    [HttpPost("{userId}/roles")]
    [EndpointName("AssignGctlUserRole")]
    [EndpointSummary("Assign a role to a user.")]
    [EndpointDescription("Prevents self-assignment and restricts protected roles to Super Admins.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AssignRole(
        string userId,
        AssignRoleRequest request,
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

        var result = await userManagementService.AssignRoleAsync(
            actorUserId,
            userId,
            request.RoleId,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed role assignment result has no error."));
    }

    [Authorize(Policy = "Permission:User.AssignRole")]
    [HttpDelete("{userId}/roles/{roleId}")]
    [EndpointName("RemoveGctlUserRole")]
    [EndpointSummary("Remove a role from a user.")]
    [EndpointDescription("Prevents self-role changes and removal of the final active Super Admin assignment.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveRole(
        string userId,
        string roleId,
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

        var result = await userManagementService.RemoveRoleAsync(
            actorUserId,
            userId,
            roleId,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed role removal result has no error."));
    }
}
