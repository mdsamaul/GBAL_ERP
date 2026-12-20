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

public sealed class RolesController(
    IRoleManagementService roleManagementService,
    IPermissionCatalog permissionCatalog,
    IAuthorizationService authorizationService) : Controller
{
    [Authorize(Policy = "Permission:Role.View")]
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

        var request = new PaginationRequest(pageNumber, pageSize, searchTerm, "name", "asc");
        var roles = await roleManagementService.GetRolesAsync(request, cancellationToken);
        var model = new RoleListViewModel(
            roles,
            request.SearchTerm,
            await HasPermissionAsync("Role.Create"),
            await HasPermissionAsync("Role.Update"),
            await HasPermissionAsync("Role.Delete"),
            await HasPermissionAsync("Role.AssignPermission"));
        return View(model);
    }

    [Authorize(Policy = "Permission:Role.View")]
    [HttpGet]
    public async Task<IActionResult> Details(string id, CancellationToken cancellationToken)
    {
        var role = await roleManagementService.GetRoleAsync(id, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        return View(new RoleDetailsViewModel(
            role,
            await HasPermissionAsync("Role.Update"),
            await HasPermissionAsync("Role.Delete"),
            await HasPermissionAsync("Role.AssignPermission")));
    }

    [Authorize(Policy = "Permission:Role.Create")]
    [HttpGet]
    public IActionResult Create() => View(new RoleNameInputModel());

    [Authorize(Policy = "Permission:Role.Create")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        RoleNameInputModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await roleManagementService.CreateRoleAsync(model.Name, cancellationToken);
        if (result.IsFailure)
        {
            var error = result.Error ??
                throw new InvalidOperationException("Failed role creation returned no error.");
            if (error.Category == ErrorCategory.Forbidden)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, error.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Role created. No permissions were assigned automatically.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "Permission:Role.Update")]
    [HttpGet]
    public async Task<IActionResult> Edit(string id, CancellationToken cancellationToken)
    {
        var role = await roleManagementService.GetRoleAsync(id, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        if (role.IsProtected)
        {
            return Forbid();
        }

        return View(new EditRoleInputModel { Id = role.Id, Name = role.Name });
    }

    [Authorize(Policy = "Permission:Role.Update")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditRoleInputModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var role = await roleManagementService.GetRoleAsync(model.Id, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        if (role.IsProtected)
        {
            return Forbid();
        }

        var result = await roleManagementService.UpdateRoleAsync(
            model.Id,
            model.Name,
            cancellationToken);
        if (result.IsFailure)
        {
            var error = result.Error ??
                throw new InvalidOperationException("Failed role update returned no error.");
            if (error.Category == ErrorCategory.Forbidden)
            {
                return Forbid();
            }

            ModelState.AddModelError(string.Empty, error.Message);
            return View(model);
        }

        TempData["SuccessMessage"] = "Role updated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [Authorize(Policy = "Permission:Role.Update")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(
        SetRoleActiveInputModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await roleManagementService.SetRoleActiveAsync(
            model.Id,
            model.IsActive,
            cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed role status update returned no error."),
                nameof(Details),
                new { id = model.Id });
        }

        TempData["SuccessMessage"] = model.IsActive ? "Role activated." : "Role deactivated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [Authorize(Policy = "Permission:Role.Delete")]
    [HttpGet]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        var role = await roleManagementService.GetRoleAsync(id, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        if (role.IsProtected || role.IsSystemRole)
        {
            return Forbid();
        }

        return View(new RoleDeleteViewModel(role));
    }

    [Authorize(Policy = "Permission:Role.Delete")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await roleManagementService.DeleteRoleAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed role deletion returned no error."),
                nameof(Index));
        }

        TempData["SuccessMessage"] = "Role deleted.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "Permission:Role.View")]
    [HttpGet]
    public async Task<IActionResult> Permissions(string id, CancellationToken cancellationToken)
    {
        var role = await roleManagementService.GetRoleAsync(id, cancellationToken);
        if (role is null)
        {
            return NotFound();
        }

        var assignedPermissions = role.Permissions.ToHashSet(StringComparer.Ordinal);
        var permissions = permissionCatalog.GetAll()
            .OrderBy(permission => permission.Module, StringComparer.Ordinal)
            .ThenBy(permission => permission.Action, StringComparer.Ordinal)
            .Select(permission => new RolePermissionEntryViewModel(
                permission,
                assignedPermissions.Contains(permission.Name)))
            .ToArray();

        return View(new RolePermissionsViewModel(
            role,
            permissions,
            await HasPermissionAsync("Role.AssignPermission")));
    }

    [Authorize(Policy = "Permission:Role.AssignPermission")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignPermission(
        string id,
        string permissionName,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Challenge();
        }

        var result = await roleManagementService.AssignPermissionAsync(
            actorUserId,
            id,
            permissionName,
            cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed permission assignment returned no error."),
                nameof(Permissions),
                new { id });
        }

        TempData["SuccessMessage"] = $"Permission {permissionName} granted.";
        return RedirectToAction(nameof(Permissions), new { id });
    }

    [Authorize(Policy = "Permission:Role.AssignPermission")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePermission(
        string id,
        string permissionName,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Challenge();
        }

        var result = await roleManagementService.RemovePermissionAsync(
            actorUserId,
            id,
            permissionName,
            cancellationToken);
        if (result.IsFailure)
        {
            return HandleOperationError(
                result.Error ??
                    throw new InvalidOperationException("Failed permission removal returned no error."),
                nameof(Permissions),
                new { id });
        }

        TempData["SuccessMessage"] = $"Permission {permissionName} removed.";
        return RedirectToAction(nameof(Permissions), new { id });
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
}
