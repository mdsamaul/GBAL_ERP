using System.Diagnostics;
using System.Security.Claims;
using GCTL.Core.Auditing;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Service.Auditing;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GCTL.UI.Core.Models;

namespace GCTL.UI.Core.Controllers;

[Authorize]
public class HomeController(
    IUserManagementService userManagementService,
    IRoleManagementService roleManagementService,
    IAuditQueryService auditQueryService,
    IPermissionResolver permissionResolver) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var permissions = string.IsNullOrWhiteSpace(userId)
            ? Array.Empty<string>()
            : await permissionResolver.GetPermissionsAsync(userId, cancellationToken);
        var canViewUsers = permissions.Contains("User.View", StringComparer.Ordinal);
        var canViewRoles = permissions.Contains("Role.View", StringComparer.Ordinal);
        var canViewAudit = permissions.Contains("Audit.View", StringComparer.Ordinal);

        var userStatistics = canViewUsers
            ? await userManagementService.GetUserStatisticsAsync(cancellationToken)
            : null;
        long? roleCount = canViewRoles
            ? (await roleManagementService.GetRolesAsync(
                new PaginationRequest(pageSize: 1),
                cancellationToken)).TotalRecords
            : null;
        var recentAuditEvents = canViewAudit
            ? (await auditQueryService.SearchAsync(
                new AuditSearchQuery(),
                new PaginationRequest(pageSize: 5),
                cancellationToken)).Items
            : Array.Empty<AuditEventSummary>();

        return View(new DashboardViewModel(
            userStatistics?.Total,
            userStatistics?.Active,
            userStatistics?.Inactive,
            userStatistics?.PendingActivation,
            roleCount,
            recentAuditEvents,
            permissions.Contains("User.Create", StringComparer.Ordinal),
            permissions.Contains("Role.Create", StringComparer.Ordinal),
            canViewAudit));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [AllowAnonymous]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
