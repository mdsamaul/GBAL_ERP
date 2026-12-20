using System.Net;
using GCTL.Core.Identity;
using GCTL.Data.Identity;
using GCTL.Service.Identity;
using GCTL.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GCTL.Web.Controllers;

[Route("[controller]/[action]")]
public sealed class AccountController(
    IAuthenticationService authenticationService,
    IUserManagementService userManagementService,
    SignInManager<GCTLUser> signInManager,
    UserManager<GCTLUser> userManager,
    RoleManager<GCTLRole> roleManager,
    IWebHostEnvironment environment,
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

    private bool CanUseInitialSetup()
    {
        var remoteAddress = HttpContext.Connection.RemoteIpAddress;
        return environment.IsDevelopment() &&
            remoteAddress is not null &&
            IPAddress.IsLoopback(remoteAddress);
    }
}
