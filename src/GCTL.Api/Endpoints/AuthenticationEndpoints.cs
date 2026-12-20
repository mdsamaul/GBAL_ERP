using GCTL.Api.Contracts;
using GCTL.Api.Middleware;
using GCTL.Core.Errors;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GCTL.Api.Endpoints;

internal static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth")
            .WithTags("Authentication")
            .AddEndpointFilter<ApiAntiforgeryFilter>();

        group.MapGet("/csrf", GetCsrfTokenAsync)
            .AllowAnonymous()
            .WithName("GetGctlAntiforgeryToken")
            .WithSummary("Get an anti-forgery token for state-changing API requests.")
            .WithDescription("Returns a request token to pair with the antiforgery cookie in X-CSRF-TOKEN headers.")
            .Produces<CsrfTokenResponse>();

        group.MapPost("/login", SignInAsync)
            .AllowAnonymous()
            .WithName("GctlApiLogin")
            .WithSummary("Sign in and create a secure API cookie session.")
            .WithDescription("Invalid, inactive, unconfirmed, and locked accounts receive a generic unauthorized response.")
            .Produces<AuthenticatedUserResponse>()
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapPost("/confirm-email", ConfirmEmailAsync)
            .AllowAnonymous()
            .WithName("ConfirmGctlEmail")
            .WithSummary("Confirm an email address using an Identity token delivered out of band.")
            .WithDescription("The application does not send confirmation tokens in responses; deliver them through a trusted channel.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/change-password", ChangePasswordAsync)
            .RequireAuthorization()
            .WithName("ChangeGctlPassword")
            .WithSummary("Change the current user's password using Identity password hashing.")
            .WithDescription("Requires the current password and the authenticated user's antiforgery token.")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPost("/logout", SignOutAsync)
            .RequireAuthorization()
            .WithName("GctlApiLogout")
            .WithSummary("Sign out the current API cookie session.")
            .WithDescription("Clears the current application cookie and requires an antiforgery token.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/me", GetCurrentUserAsync)
            .RequireAuthorization()
            .WithName("GetGctlCurrentUser")
            .WithSummary("Get the current user's safe identity profile.")
            .WithDescription("Returns only profile, status, and role data; password hashes and security stamps are never exposed.")
            .Produces<AuthenticatedUserResponse>()
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/permissions", GetPermissionCatalog)
            .RequireAuthorization(PermissionPolicyProvider.For("Role.AssignPermission"))
            .WithName("GetGctlPermissionCatalog")
            .WithSummary("List permission definitions available for role assignment.")
            .WithDescription("Requires Role.AssignPermission; listing definitions alone does not grant their permissions.")
            .Produces<IReadOnlyList<PermissionResponse>>()
            .Produces(StatusCodes.Status403Forbidden);

        return endpoints;
    }

    private static Ok<CsrfTokenResponse> GetCsrfTokenAsync(
        HttpContext httpContext,
        IAntiforgery antiforgery,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var tokens = antiforgery.GetAndStoreTokens(httpContext);
        var token = tokens.RequestToken ??
            throw new InvalidOperationException("The anti-forgery token could not be generated.");
        return TypedResults.Ok(new CsrfTokenResponse(token));
    }

    private static async Task<Results<Ok<AuthenticatedUserResponse>, UnauthorizedHttpResult>> SignInAsync(
        LoginRequest request,
        IAuthenticationService authenticationService,
        CancellationToken cancellationToken)
    {
        var outcome = await authenticationService.SignInAsync(
            request.UserName,
            request.Password,
            request.RememberMe,
            cancellationToken);

        if (outcome.Status != Core.Identity.IdentityLoginStatus.Succeeded)
        {
            return TypedResults.Unauthorized();
        }

        var user = outcome.User ??
            throw new InvalidOperationException("Successful authentication did not return a user profile.");
        return TypedResults.Ok(ApiResponseMapper.ToAuthenticatedResponse(user));
    }

    private static async Task<NoContent> SignOutAsync(
        IAuthenticationService authenticationService,
        CancellationToken cancellationToken)
    {
        await authenticationService.SignOutAsync(cancellationToken);
        return TypedResults.NoContent();
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> ConfirmEmailAsync(
        ConfirmEmailRequest request,
        IEmailConfirmationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ConfirmEmailAsync(request.UserId, request.Token, cancellationToken);
        return result.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed email confirmation result has no error."));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> ChangePasswordAsync(
        ChangePasswordRequest request,
        HttpContext httpContext,
        IUserManagementService service,
        IAuthenticationService authenticationService,
        CancellationToken cancellationToken)
    {
        var userId = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ApiErrorResults.From(new Error(
                "Authentication.Required",
                "Authentication is required.",
                ErrorCategory.Unauthorized));
        }

        var result = await service.ChangePasswordAsync(
            userId,
            userId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);
        if (result.IsFailure)
        {
            return ApiErrorResults.From(result.Error ??
                throw new InvalidOperationException("Failed password change result has no error."));
        }

        var refresh = await authenticationService.RefreshCurrentSignInAsync(cancellationToken);
        return refresh.IsSuccess
            ? TypedResults.NoContent()
            : ApiErrorResults.From(refresh.Error ??
                throw new InvalidOperationException("Failed session refresh result has no error."));
    }

    private static async Task<Results<Ok<AuthenticatedUserResponse>, UnauthorizedHttpResult>> GetCurrentUserAsync(
        IAuthenticationService authenticationService,
        CancellationToken cancellationToken)
    {
        var user = await authenticationService.GetCurrentUserAsync(cancellationToken);
        return user is null
            ? TypedResults.Unauthorized()
            : TypedResults.Ok(ApiResponseMapper.ToAuthenticatedResponse(user));
    }

    private static Ok<IReadOnlyList<PermissionResponse>> GetPermissionCatalog(
        GCTL.Core.Identity.IPermissionCatalog catalog,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var permissions = Array.AsReadOnly(
            catalog.GetAll()
                .Select(permission => new PermissionResponse(
                    permission.Name,
                    permission.Module,
                    permission.Action,
                    permission.Description))
                .ToArray());
        return TypedResults.Ok<IReadOnlyList<PermissionResponse>>(permissions);
    }
}
