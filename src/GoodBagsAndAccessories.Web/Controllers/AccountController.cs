using System.Net;
using GoodBagsAndAccessories.Data.Identity;
using GoodBagsAndAccessories.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GoodBagsAndAccessories.Web.Controllers;

[Route("[controller]/[action]")]
public sealed class AccountController(
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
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

        var result = await signInManager.PasswordSignInAsync(
            model.UserName,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return RedirectToLocal(model.ReturnUrl);
        }

        ModelState.AddModelError(
            string.Empty,
            result.IsLockedOut
                ? "This account is temporarily locked. Try again later."
                : "The username or password is incorrect.");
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

            var user = new ApplicationUser
            {
                DisplayName = model.DisplayName,
                UserName = model.UserName,
                Email = model.Email,
                EmailConfirmed = true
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

            logger.LogInformation("Initial development account created for {UserName}.", user.UserName);
            await signInManager.SignInAsync(user, isPersistent: false);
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
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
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
            return View(model);
        }

        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var result = await userManager.ChangePasswordAsync(
            user,
            model.CurrentPassword,
            model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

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

    private bool CanUseInitialSetup()
    {
        var remoteAddress = HttpContext.Connection.RemoteIpAddress;
        return environment.IsDevelopment() &&
            (remoteAddress is null || IPAddress.IsLoopback(remoteAddress));
    }
}
