using System.Security.Claims;
using GCTL.Api.Contracts;
using GCTL.Api.Mapping;
using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace GCTL.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Tags("Authentication")]
public sealed class AuthenticationController(
    IAntiforgery antiforgery,
    IAuthenticationService authenticationService,
    IAccountEmailService accountEmailService,
    IEmailConfirmationService emailConfirmationService,
    IUserManagementService userManagementService,
    IPermissionCatalog permissionCatalog) : ApiControllerBase
{
    [AllowAnonymous]
    [HttpGet("csrf")]
    [EndpointName("GetGctlAntiforgeryToken")]
    [EndpointSummary("Get an anti-forgery token for state-changing API requests.")]
    [EndpointDescription("Returns a request token to pair with the antiforgery cookie in X-CSRF-TOKEN headers.")]
    [ProducesResponseType<CsrfTokenResponse>(StatusCodes.Status200OK)]
    public ActionResult<CsrfTokenResponse> GetCsrfToken(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        var token = tokens.RequestToken ??
            throw new InvalidOperationException("The anti-forgery token could not be generated.");
        return Ok(new CsrfTokenResponse(token));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [EndpointName("GctlApiLogin")]
    [EndpointSummary("Sign in and create a secure API cookie session.")]
    [EndpointDescription("Invalid, inactive, unconfirmed, and locked accounts receive a generic unauthorized response.")]
    [ProducesResponseType<AuthenticatedUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthenticatedUserResponse>> SignIn(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var outcome = await authenticationService.SignInAsync(
            request.UserName,
            request.Password,
            request.RememberMe,
            cancellationToken);

        if (outcome.Status != IdentityLoginStatus.Succeeded)
        {
            return Unauthorized();
        }

        var user = outcome.User ??
            throw new InvalidOperationException("Successful authentication did not return a user profile.");
        return Ok(ApiResponseMapper.ToAuthenticatedResponse(user));
    }

    [AllowAnonymous]
    [EnableRateLimiting("account-email")]
    [HttpPost("confirm-email")]
    [EndpointName("ConfirmGctlEmail")]
    [EndpointSummary("Confirm an email address using an Identity token delivered out of band.")]
    [EndpointDescription("The application does not send confirmation tokens in responses; deliver them through a trusted channel.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmEmail(
        ConfirmEmailRequest request,
        CancellationToken cancellationToken)
    {
        var result = await emailConfirmationService.ConfirmEmailAsync(
            request.UserId,
            request.Token,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed email confirmation result has no error."));
    }

    [AllowAnonymous]
    [EnableRateLimiting("account-email")]
    [HttpPost("confirmation-email")]
    [EndpointName("RequestGctlEmailConfirmation")]
    [EndpointSummary("Send a confirmation email when the account requires one.")]
    [EndpointDescription("Always returns the same accepted response so callers cannot discover whether an email belongs to an account.")]
    [ProducesResponseType<AccountEmailRequestAcceptedResponse>(StatusCodes.Status202Accepted)]
    public async Task<ActionResult<AccountEmailRequestAcceptedResponse>> RequestEmailConfirmation(
        AccountEmailRequest request,
        CancellationToken cancellationToken)
    {
        await accountEmailService.RequestEmailConfirmationAsync(request.Email, cancellationToken);
        return Accepted(new AccountEmailRequestAcceptedResponse(
            "If the account needs confirmation, instructions will be sent."));
    }

    [AllowAnonymous]
    [EnableRateLimiting("account-email")]
    [HttpPost("password-reset/request")]
    [EndpointName("RequestGctlPasswordReset")]
    [EndpointSummary("Request a password-reset email.")]
    [EndpointDescription("Always returns the same accepted response so callers cannot discover whether an email belongs to an account.")]
    [ProducesResponseType<AccountEmailRequestAcceptedResponse>(StatusCodes.Status202Accepted)]
    public async Task<ActionResult<AccountEmailRequestAcceptedResponse>> RequestPasswordReset(
        AccountEmailRequest request,
        CancellationToken cancellationToken)
    {
        await accountEmailService.RequestPasswordResetAsync(request.Email, cancellationToken);
        return Accepted(new AccountEmailRequestAcceptedResponse(
            "If the account is eligible, reset instructions will be sent."));
    }

    [AllowAnonymous]
    [EnableRateLimiting("account-email")]
    [HttpPost("password-reset/confirm")]
    [EndpointName("ConfirmGctlPasswordReset")]
    [EndpointSummary("Reset a password using its Identity token.")]
    [EndpointDescription("Tokens expire after two hours and are accepted only for active, email-confirmed accounts.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await accountEmailService.ResetPasswordAsync(
            request.UserId,
            request.Token,
            request.NewPassword,
            cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : FromError(result.Error ??
                throw new InvalidOperationException("Failed password reset result has no error."));
    }

    [Authorize]
    [HttpPost("change-password")]
    [EndpointName("ChangeGctlPassword")]
    [EndpointSummary("Change the current user's password using Identity password hashing.")]
    [EndpointDescription("Requires the current password and the authenticated user's antiforgery token.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return FromError(new Error(
                "Authentication.Required",
                "Authentication is required.",
                ErrorCategory.Unauthorized));
        }

        var result = await userManagementService.ChangePasswordAsync(
            userId,
            userId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);
        if (result.IsFailure)
        {
            return FromError(result.Error ??
                throw new InvalidOperationException("Failed password change result has no error."));
        }

        var refresh = await authenticationService.RefreshCurrentSignInAsync(cancellationToken);
        return refresh.IsSuccess
            ? NoContent()
            : FromError(refresh.Error ??
                throw new InvalidOperationException("Failed session refresh result has no error."));
    }

    [Authorize]
    [HttpPost("logout")]
    [EndpointName("GctlApiLogout")]
    [EndpointSummary("Sign out the current API cookie session.")]
    [EndpointDescription("Clears the current application cookie and requires an antiforgery token.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SignOut(CancellationToken cancellationToken)
    {
        await authenticationService.SignOutAsync(cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [EndpointName("GetGctlCurrentUser")]
    [EndpointSummary("Get the current user's safe identity profile.")]
    [EndpointDescription("Returns only profile, status, and role data; password hashes and security stamps are never exposed.")]
    [ProducesResponseType<AuthenticatedUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthenticatedUserResponse>> GetCurrentUser(
        CancellationToken cancellationToken)
    {
        var user = await authenticationService.GetCurrentUserAsync(cancellationToken);
        return user is null
            ? Unauthorized()
            : Ok(ApiResponseMapper.ToAuthenticatedResponse(user));
    }

    [Authorize(Policy = "Permission:Role.AssignPermission")]
    [HttpGet("permissions")]
    [EndpointName("GetGctlPermissionCatalog")]
    [EndpointSummary("List permission definitions available for role assignment.")]
    [EndpointDescription("Requires Role.AssignPermission; listing definitions alone does not grant their permissions.")]
    [ProducesResponseType<IReadOnlyList<PermissionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<IReadOnlyList<PermissionResponse>> GetPermissionCatalog(
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var permissions = Array.AsReadOnly(
            permissionCatalog.GetAll()
                .Select(permission => new PermissionResponse(
                    permission.Name,
                    permission.Module,
                    permission.Action,
                    permission.Description))
                .ToArray());
        return Ok(permissions);
    }
}
