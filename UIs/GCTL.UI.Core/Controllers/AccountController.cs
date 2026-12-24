using System.Net;
using GCTL.Core.Helpers;
using GCTL.Core.Identity;
using GCTL.Data.Context;
using GCTL.Data.Identity;
using GCTL.Service.Identity;
using GCTL.UI.Core.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;

namespace GCTL.UI.Core.Controllers;

[Route("[controller]/[action]")]
public sealed class AccountController(
    IAuthenticationService authenticationService,
    IUserManagementService userManagementService,
    IAccountEmailService accountEmailService,
    SignInManager<GCTLUser> signInManager,
    UserManager<GCTLUser> userManager,
    RoleManager<GCTLRole> roleManager,
    IWebHostEnvironment environment,
    GctlHrmContext hrmContext,
    ILogger<AccountController> logger) : Controller
{
    private static readonly SemaphoreSlim InitialSetupLock = new(1, 1);

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ShowInitialSetup"] = CanUseInitialSetup();
        return View(new LoginInputModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInputModel model)
    {
        ViewData["ShowInitialSetup"] = CanUseInitialSetup();
        if (!ModelState.IsValid)
        {
            ClearLoginPassword(model);
            return View(model);
        }

        var result = await authenticationService.SignInAsync(
            model.UserName,
            model.Password,
            model.RememberMe,
            HttpContext.RequestAborted);

        if (result.Status == IdentityLoginStatus.Succeeded)
        {
            return RedirectToLocal(model.ReturnUrl);
        }

        if (await TrySignInFromCoreUserInfoAsync(model.UserName, model.Password, model.RememberMe, HttpContext.RequestAborted))
        {
            return RedirectToLocal(model.ReturnUrl);
        }

        logger.LogWarning("Authentication attempt rejected with status {AuthenticationStatus}.", result.Status);
        ModelState.AddModelError(
            string.Empty,
            "The username or password is incorrect, or the account is unavailable.");
        ClearLoginPassword(model);
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Setup()
    {
        if (!CanUseInitialSetup())
        {
            return NotFound();
        }

        if (await userManager.Users.AnyAsync())
        {
            return RedirectToAction(nameof(Login));
        }

        return View(new InitialAccountInputModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Setup(InitialAccountInputModel model)
    {
        if (!CanUseInitialSetup())
        {
            return NotFound();
        }

        await InitialSetupLock.WaitAsync(HttpContext.RequestAborted);
        try
        {
            if (await userManager.Users.AnyAsync())
            {
                return RedirectToAction(nameof(Login));
            }

            if (!ModelState.IsValid)
            {
                ClearInitialAccountPassword(model);
                return View(model);
            }

            var superAdminRole = await roleManager.FindByNameAsync(IdentitySystemRoles.SuperAdmin);
            if (superAdminRole is null)
            {
                ModelState.AddModelError(string.Empty, "System roles are unavailable. Apply the reviewed schema migration.");
                ClearInitialAccountPassword(model);
                return View(model);
            }

            var user = new GCTLUser
            {
                DisplayName = model.DisplayName,
                UserName = model.UserName,
                Email = model.Email,
                EmailConfirmed = true,
                Status = UserAccountStatus.Active
            };
            var result = await userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                ClearInitialAccountPassword(model);
                return View(model);
            }

            var roleAssignment = await userManager.AddToRoleAsync(user, superAdminRole.Name!);
            if (!roleAssignment.Succeeded)
            {
                var rollback = await userManager.DeleteAsync(user);
                if (!rollback.Succeeded)
                {
                    logger.LogCritical("Initial account role assignment and rollback both failed.");
                }

                ModelState.AddModelError(
                    string.Empty,
                    rollback.Succeeded
                        ? "The initial account could not be provisioned. Please retry."
                        : "Initial account provisioning needs administrator attention.");
                ClearInitialAccountPassword(model);
                return View(model);
            }

            logger.LogInformation("Initial development administrator account created.");
            var signInOutcome = await authenticationService.SignInAsync(
                user.UserName!,
                model.Password,
                rememberMe: false,
                HttpContext.RequestAborted);
            if (signInOutcome.Status != IdentityLoginStatus.Succeeded)
            {
                TempData["ErrorMessage"] = "The account was created. Sign in with the credentials you entered.";
                return RedirectToAction(nameof(Login));
            }

            return RedirectToAction("Index", "Home");
        }
        finally
        {
            InitialSetupLock.Release();
        }
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await authenticationService.SignOutAsync(cancellationToken);
        return RedirectToAction(nameof(Login));
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordInputModel());

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordInputModel model)
    {
        if (!ModelState.IsValid)
        {
            ClearChangePassword(model);
            return View(model);
        }

        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        if (user.Status != UserAccountStatus.Active)
        {
            await authenticationService.SignOutAsync(HttpContext.RequestAborted);
            return Forbid();
        }

        var result = await userManagementService.ChangePasswordAsync(
            user.Id,
            user.Id,
            model.CurrentPassword,
            model.NewPassword,
            HttpContext.RequestAborted);

        if (result.IsFailure)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error?.Message ??
                    throw new InvalidOperationException("Failed password change result has no error."));
            ClearChangePassword(model);
            return View(model);
        }

        await signInManager.RefreshSignInAsync(user);
        TempData["SuccessMessage"] = "Password updated.";
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword() => View(new AccountEmailInputModel());

    [AllowAnonymous]
    [EnableRateLimiting("account-email")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(
        AccountEmailInputModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await accountEmailService.RequestPasswordResetAsync(model.Email, cancellationToken);
        return RedirectToAction(nameof(PasswordResetRequested));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult PasswordResetRequested() =>
        View("EmailRequestComplete", "If an eligible account matches that email address, reset instructions will be sent.");

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResendConfirmation() => View(new AccountEmailInputModel());

    [AllowAnonymous]
    [EnableRateLimiting("account-email")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendConfirmation(
        AccountEmailInputModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await accountEmailService.RequestEmailConfirmationAsync(model.Email, cancellationToken);
        return RedirectToAction(nameof(ConfirmationEmailRequested));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ConfirmationEmailRequested() =>
        View("EmailRequestComplete", "If an account needs email confirmation, instructions will be sent.");

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ConfirmEmail(string? userId, string? token)
    {
        SetSensitiveResponseHeaders();
        return View(new ConfirmEmailInputModel
        {
            UserId = userId ?? string.Empty,
            Token = token ?? string.Empty
        });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmEmail(
        ConfirmEmailInputModel model,
        CancellationToken cancellationToken)
    {
        SetSensitiveResponseHeaders();
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await accountEmailService.ConfirmEmailAsync(
            model.UserId,
            model.Token,
            cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddModelError(
                string.Empty,
                "The confirmation link is invalid or expired. Request a new confirmation email.");
            model.Token = string.Empty;
            ModelState.Remove(nameof(model.Token));
            return View(model);
        }

        return View("EmailRequestComplete", "Email address confirmed. An administrator must activate your account before sign-in.");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPassword(string? userId, string? token)
    {
        SetSensitiveResponseHeaders();
        return View(new ResetPasswordInputModel
        {
            UserId = userId ?? string.Empty,
            Token = token ?? string.Empty
        });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordInputModel model,
        CancellationToken cancellationToken)
    {
        SetSensitiveResponseHeaders();
        if (!ModelState.IsValid)
        {
            ClearResetPassword(model);
            return View(model);
        }

        var result = await accountEmailService.ResetPasswordAsync(
            model.UserId,
            model.Token,
            model.NewPassword,
            cancellationToken);
        if (result.IsFailure)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error?.Message ??
                    throw new InvalidOperationException("Failed password reset result has no error."));
            ClearResetPassword(model);
            return View(model);
        }

        return RedirectToAction(nameof(PasswordResetComplete));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult PasswordResetComplete() => View();

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();

    private IActionResult RedirectToLocal(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Home");

    private void ClearLoginPassword(LoginInputModel model)
    {
        model.Password = string.Empty;
        ModelState.Remove(nameof(model.Password));
    }

    private void ClearInitialAccountPassword(InitialAccountInputModel model)
    {
        model.Password = string.Empty;
        model.ConfirmPassword = string.Empty;
        ModelState.Remove(nameof(model.Password));
        ModelState.Remove(nameof(model.ConfirmPassword));
    }

    private void ClearChangePassword(ChangePasswordInputModel model)
    {
        model.CurrentPassword = string.Empty;
        model.NewPassword = string.Empty;
        model.ConfirmPassword = string.Empty;
        ModelState.Remove(nameof(model.CurrentPassword));
        ModelState.Remove(nameof(model.NewPassword));
        ModelState.Remove(nameof(model.ConfirmPassword));
    }

    private void ClearResetPassword(ResetPasswordInputModel model)
    {
        model.NewPassword = string.Empty;
        model.ConfirmPassword = string.Empty;
        ModelState.Remove(nameof(model.NewPassword));
        ModelState.Remove(nameof(model.ConfirmPassword));
    }

    private void SetSensitiveResponseHeaders()
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers.Pragma = "no-cache";
        Response.Headers["Referrer-Policy"] = "no-referrer";
    }

    private async Task<bool> TrySignInFromCoreUserInfoAsync(
        string userName,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
        {
            return false;
        }

        var normalizedName = userName.Trim();
        var coreUser = await hrmContext.CoreUserInfos
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == normalizedName, cancellationToken);

        if (coreUser == null)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(coreUser.Status) &&
            !string.Equals(coreUser.Status, "Active", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(coreUser.Status, "1", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(coreUser.Status, "true", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var storedPlain = UserPasswordCipher.DecryptOrEmpty(coreUser.Password);
        if (string.IsNullOrEmpty(storedPlain))
        {
            storedPlain = coreUser.Password ?? string.Empty;
        }

        if (!string.Equals(storedPlain, password, StringComparison.Ordinal))
        {
            return false;
        }

        var identityUser = await userManager.FindByNameAsync(normalizedName);
        if (identityUser == null)
        {
            var email = !string.IsNullOrWhiteSpace(coreUser.OffEmail)
                ? coreUser.OffEmail.Trim()
                : (!string.IsNullOrWhiteSpace(coreUser.PerEmail) ? coreUser.PerEmail.Trim() : $"{normalizedName}@gctl.local");

            identityUser = new GCTLUser
            {
                UserName = normalizedName,
                Email = email,
                DisplayName = $"{coreUser.FirstName} {coreUser.LastName}".Trim() is { Length: > 0 } dn ? dn : normalizedName,
                EmailConfirmed = true,
                Status = UserAccountStatus.Active
            };
            identityUser.PasswordHash = userManager.PasswordHasher.HashPassword(identityUser, password);

            var createResult = await userManager.CreateAsync(identityUser);
            if (!createResult.Succeeded)
            {
                return false;
            }
        }
        else
        {
            identityUser.PasswordHash = userManager.PasswordHasher.HashPassword(identityUser, password);
            identityUser.EmailConfirmed = true;
            identityUser.Status = UserAccountStatus.Active;
            await userManager.UpdateAsync(identityUser);
        }

        var targetRole = string.Equals(coreUser.Role, "Admin", StringComparison.OrdinalIgnoreCase)
            ? IdentitySystemRoles.SuperAdmin
            : "User";

        if (await roleManager.RoleExistsAsync(targetRole) &&
            !await userManager.IsInRoleAsync(identityUser, targetRole))
        {
            await userManager.AddToRoleAsync(identityUser, targetRole);
        }

        await signInManager.SignInAsync(identityUser, rememberMe);
        return true;
    }

    private bool CanUseInitialSetup()
    {
        var remoteAddress = HttpContext.Connection.RemoteIpAddress;
        return environment.IsDevelopment() &&
            remoteAddress is not null &&
            IPAddress.IsLoopback(remoteAddress);
    }
}
