using GCTL.Api.Contracts;
using GCTL.Api.Middleware;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Core.Results;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GCTL.Api.Endpoints;

internal static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/users").WithTags("Users");

        group.MapGet("/", GetUsersAsync)
            .RequireAuthorization(PermissionPolicyProvider.For("User.View"))
            .WithName("GetGctlUsers")
            .WithSummary("Search and paginate user accounts.")
            .WithDescription("Applies server-side search, sorting, and bounded pagination.")
            .Produces<PaginationResponse<UserResponse>>()
            .Produces(StatusCodes.Status403Forbidden);

        group.MapGet("/{userId}", GetUserAsync)
            .RequireAuthorization(PermissionPolicyProvider.For("User.View"))
            .WithName("GetGctlUser")
            .WithSummary("Get a safe user profile.")
            .WithDescription("Does not expose password hashes, security stamps, or other sensitive Identity fields.")
            .Produces<UserResponse>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateUserAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("User.Create"))
            .WithName("CreateGctlUser")
            .WithSummary("Create a user using the ASP.NET Core Identity password hasher.")
            .WithDescription("New users start pending activation and email confirmation; no role is assigned automatically.")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status403Forbidden);

        group.MapPut("/{userId}", UpdateUserAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("User.Update"))
            .WithName("UpdateGctlUser")
            .WithSummary("Update a user's profile.")
            .WithDescription("Updates display name, department, and job title without exposing Identity internals.")
            .Produces<UserResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPut("/{userId}/status", SetUserStatusAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("User.Update"))
            .WithName("SetGctlUserStatus")
            .WithSummary("Activate, deactivate, or keep a user pending activation.")
            .WithDescription("Prevents self-status changes and protects the final active Super Admin.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{userId}", DeleteUserAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("User.Delete"))
            .WithName("DeleteGctlUser")
            .WithSummary("Delete a user account while preserving append-only audit events.")
            .WithDescription("Prevents self-deletion and deletion of the final active Super Admin.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost("/{userId}/roles", AssignRoleAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("User.AssignRole"))
            .WithName("AssignGctlUserRole")
            .WithSummary("Assign a role to a user.")
            .WithDescription("Prevents self-assignment and restricts protected roles to Super Admins.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group.MapDelete("/{userId}/roles/{roleId}", RemoveRoleAsync)
            .AddEndpointFilter<ApiAntiforgeryFilter>()
            .RequireAuthorization(PermissionPolicyProvider.For("User.AssignRole"))
            .WithName("RemoveGctlUserRole")
            .WithSummary("Remove a role from a user.")
            .WithDescription("Prevents self-role changes and removal of the final active Super Admin assignment.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status409Conflict);

        return endpoints;
    }

    private static async Task<Ok<PaginationResponse<UserResponse>>> GetUsersAsync(
        [AsParameters] PaginationQuery query,
        IUserManagementService service,
        CancellationToken cancellationToken)
    {
        var request = query.ToRequest();
        var page = await service.GetUsersAsync(request, cancellationToken);
        var result = PaginationResponse<UserResponse>.Create(
            request,
            page.Items.Select(ApiResponseMapper.ToResponse),
            page.TotalRecords);
        return TypedResults.Ok(result);
    }

    private static async Task<Results<Ok<UserResponse>, NotFound>> GetUserAsync(
        string userId,
        IUserManagementService service,
        CancellationToken cancellationToken)
    {
        var user = await service.GetUserAsync(userId, cancellationToken);
        return user is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(ApiResponseMapper.ToResponse(user));
    }

    private static async Task<Results<Created<UserResponse>, ProblemHttpResult>> CreateUserAsync(
        CreateUserRequest request,
        IUserManagementService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateUserAsync(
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
            return ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
        }

        var user = ApiResponseMapper.ToResponse(result.Value ??
            throw new InvalidOperationException("Successful user creation returned no profile."));
        return TypedResults.Created($"/api/users/{user.Id}", user);
    }

    private static async Task<Results<Ok<UserResponse>, ProblemHttpResult>> UpdateUserAsync(
        string userId,
        UpdateUserRequest request,
        IUserManagementService service,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateUserAsync(
            userId,
            new UpdateIdentityUser(request.DisplayName, request.Department, request.JobTitle),
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(ApiResponseMapper.ToResponse(result.Value ??
                throw new InvalidOperationException("Successful user update returned no profile.")))
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed identity result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> SetUserStatusAsync(
        string userId,
        SetUserStatusRequest request,
        HttpContext httpContext,
        IUserManagementService service,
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

        var result = await service.SetUserStatusAsync(
            actorUserId,
            userId,
            request.Status,
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed status update result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> DeleteUserAsync(
        string userId,
        HttpContext httpContext,
        IUserManagementService service,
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

        var result = await service.DeleteUserAsync(actorUserId, userId, cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed user deletion result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> AssignRoleAsync(
        string userId,
        AssignRoleRequest request,
        HttpContext httpContext,
        IUserManagementService service,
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

        var result = await service.AssignRoleAsync(
            actorUserId,
            userId,
            request.RoleId,
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed role assignment result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> RemoveRoleAsync(
        string userId,
        string roleId,
        HttpContext httpContext,
        IUserManagementService service,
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

        var result = await service.RemoveRoleAsync(actorUserId, userId, roleId, cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed role removal result has no error."));
    }
}
