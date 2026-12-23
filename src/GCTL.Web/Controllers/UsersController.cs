using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Service.Identity;
using GCTL.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.Web.Controllers;

public sealed class UsersController(
    IUserManagementService userManagementService,
    IAccountEmailService accountEmailService,
    IRoleManagementService roleManagementService,
    IAuthorizationService authorizationService) : Controller
{
    [Authorize(Policy = "Permission:User.View")]
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, PageRequest.MaximumPageSize)] int pageSize = PageRequest.DefaultPageSize,
        [FromQuery, StringLength(128)] string? searchTerm = null,
        CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var request = new PaginationRequest(
            pageNumber,
            pageSize,
            searchTerm,
            sortColumn: "createdAtUtc",
            sortOrder: "desc");
        var users = await userManagementService.GetUsersAsync(request, cancellationToken);
        var model = new UsersIndexViewModel(
            users,
            request.SearchTerm,
            await HasPermissionAsync("User.Create"),
            await HasPermissionAsync("User.Update"),
            await HasPermissionAsync("User.Delete"),
            await HasPermissionAsync("User.AssignRole"));
        return View(model);
    }

    [Authorize(Policy = "Permission:User.View")]
    [HttpGet]
    public async Task<IActionResult> Details(string id, CancellationToken cancellationToken)
    {
        var user = await userManagementService.GetUserAsync(id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        var roles = await roleManagementService.GetRolesAsync(
            new PaginationRequest(pageSize: PageRequest.MaximumPageSize, sortOrder: "asc"),
            cancellationToken);
        var assignedRoleNames = user.Roles.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var roleOptions = roles.Items
            .Select(role => new UserRoleOption(
                role.Id,
                role.Name,
                role.IsActive,
                assignedRoleNames.Contains(role.Name),
                role.IsProtected))
            .ToArray();
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return View(new UserDetailsViewModel(
            user,
            roleOptions,
            await HasPermissionAsync("User.Update"),
            await HasPermissionAsync("User.Delete"),
            await HasPermissionAsync("User.AssignRole"),
            string.Equals(currentUserId, user.Id, StringComparison.Ordinal)));
    }

    [Authorize(Policy = "Permission:User.Create")]
    [HttpGet]
    public IActionResult Create() => View(new CreateUserInputModel());

    [Authorize(Policy = "Permission:User.Create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateUserInputModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ClearCreatePassword(model);
            return View(model);
        }

        var result = await userManagementService.CreateUserAsync(
            new NewIdentityUser(
                model.UserName,
                model.Email,
                model.DisplayName,
                model.Department,
                model.JobTitle,
                model.Password),
            cancellationToken);
        if (result.IsFailure)
        {
            var error = result.Error ??
                throw new InvalidOperationException("Failed user creation returned no error.");
            if (error.Category == ErrorCategory.Forbidden)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, error.Message);
            ClearCreatePassword(model);
            return View(model);
        }

        var createdUser = result.Value ??
            throw new InvalidOperationException("Successful user creation returned no profile.");
        var confirmation = await accountEmailService.SendConfirmationEmailAsync(
            createdUser.Id,
            cancellationToken);
        if (confirmation.IsSuccess)
        {
            TempData["SuccessMessage"] =
                "User created and confirmation email sent. The account remains pending activation, and no role was assigned.";
        }
        else
        {
            TempData["ErrorMessage"] =
                "User created, but the confirmation email could not be sent. Check email configuration and retry from user details.";
        }

        return RedirectToAction(nameof(Details), new { id = createdUser.Id });
    }

    [Authorize(Policy = "Permission:User.Update")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var user = await userManagementService.GetUserAsync(id, cancellationToken);
        return user is null
            ? NotFound()
            : View(new EditUserInputModel
            {
                Id = user.Id,
                DisplayName = user.DisplayName ?? string.Empty,
                Department = user.Department,
                JobTitle = user.JobTitle
            });
    }

    [Authorize(Policy = "Permission:User.Update")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditUserInputModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await userManagementService.UpdateUserAsync(
            model.Id,
            new UpdateIdentityUser(model.DisplayName, model.Department, model.JobTitle),
            cancellationToken);
        if (result.IsFailure)
        {
            var error = result.Error ??
                throw new InvalidOperationException("Failed user update returned no error.");
            if (error.Category == ErrorCategory.Forbidden)
            {
                return Forbid();
            }

            if (error.Category == ErrorCategory.NotFound)
            {
                return NotFound();
            }

            ModelState.AddModelError(string.Empty, error.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "User profile updated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [Authorize(Policy = "Permission:User.Update")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetStatus(
        string userId,
        UserAccountStatus status,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!Enum.IsDefined(status))
        {
            ModelState.AddModelError(nameof(status), "Select a valid account status.");
            return BadRequest(ModelState);
        }

        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Challenge();
        }

        var result = await userManagementService.SetUserStatusAsync(
            actorUserId,
            userId,
            status,
            cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed user status change returned no error."),
                nameof(Details),
                new { id = userId });
        }

        TempData["SuccessMessage"] = $"User status changed to {status}.";
        return RedirectToAction(nameof(Details), new { id = userId });
    }

    [Authorize(Policy = "Permission:User.Update")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendConfirmationEmail(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await accountEmailService.SendConfirmationEmailAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed confirmation delivery returned no error."),
                nameof(Details),
                new { id });
        }

        TempData["SuccessMessage"] = "Confirmation email sent.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = "Permission:User.Delete")]
    [HttpGet]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        var user = await userManagementService.GetUserAsync(id, cancellationToken);
        if (user is null)
        {
            return NotFound();
        }

        if (string.Equals(User.FindFirstValue(ClaimTypes.NameIdentifier), id, StringComparison.Ordinal))
        {
            return Forbid();
        }

        return View(new DeleteUserViewModel(user));
    }

    [Authorize(Policy = "Permission:User.Delete")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        string id,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Challenge();
        }

        var result = await userManagementService.DeleteUserAsync(actorUserId, id, cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed user deletion returned no error."),
                nameof(Details),
                new { id });
        }

        TempData["SuccessMessage"] = "User deleted.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "Permission:User.AssignRole")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(
        string userId,
        string roleId,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Challenge();
        }

        var result = await userManagementService.AssignRoleAsync(
            actorUserId,
            userId,
            roleId,
            cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed role assignment returned no error."),
                nameof(Details),
                new { id = userId });
        }

        TempData["SuccessMessage"] = "Role assigned to user.";
        return RedirectToAction(nameof(Details), new { id = userId });
    }

    [Authorize(Policy = "Permission:User.AssignRole")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRole(
        string userId,
        string roleId,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Challenge();
        }

        var result = await userManagementService.RemoveRoleAsync(
            actorUserId,
            userId,
            roleId,
            cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed role removal returned no error."),
                nameof(Details),
                new { id = userId });
        }

        TempData["SuccessMessage"] = "Role removed from user.";
        return RedirectToAction(nameof(Details), new { id = userId });
    }

    private async Task<bool> HasPermissionAsync(string permissionName) =>
        (await authorizationService.AuthorizeAsync(User, $"Permission:{permissionName}")).Succeeded;

    private IActionResult HandleOperationError(
        Error error,
        string action,
        object? routeValues = null)
    {
        switch (error.Category)
        {
            case ErrorCategory.Unauthorized:
                return Challenge();
            case ErrorCategory.Forbidden:
                return Forbid();
            case ErrorCategory.NotFound:
                return NotFound();
            default:
                TempData["ErrorMessage"] = error.Message;
                return RedirectToAction(action, routeValues);
        }
    }

    private void ClearCreatePassword(CreateUserInputModel model)
    {
        model.Password = string.Empty;
        model.ConfirmPassword = string.Empty;
        ModelState.Remove(nameof(model.Password));
        ModelState.Remove(nameof(model.ConfirmPassword));
    }
}
