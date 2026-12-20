using GCTL.Core.Auditing;
using GCTL.Core.Pagination;
using GCTL.Service.Auditing;
using GCTL.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.Web.Controllers;

public sealed class AuditController(IAuditQueryService auditQueryService) : Controller
{
    [Authorize(Policy = "Permission:Audit.View")]
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery] AuditSearchInputModel search,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (search.FromDate is { } fromDate &&
            search.ToDate is { } toDate &&
            fromDate > toDate)
        {
            return BadRequest("The start date must not be after the end date.");
        }

        var request = new PaginationRequest(
            search.PageNumber,
            search.PageSize,
            sortOrder: "desc");
        var query = new AuditSearchQuery(
            search.ActorUserId,
            search.Action,
            search.Module,
            search.EntityName,
            search.EntityId,
            ToStartOfUtcDay(search.FromDate),
            ToEndOfUtcDay(search.ToDate));
        var events = await auditQueryService.SearchAsync(query, request, cancellationToken);
        return View(new AuditListViewModel(events, search));
    }

    [Authorize(Policy = "Permission:Audit.View")]
    [HttpGet]
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var auditEvent = await auditQueryService.GetByIdAsync(id, cancellationToken);
        return auditEvent is null
            ? NotFound()
            : View(new AuditDetailsViewModel(auditEvent));
    }

    private static DateTimeOffset? ToStartOfUtcDay(DateOnly? date) =>
        date is { } value
            ? new DateTimeOffset(value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc))
            : null;

    private static DateTimeOffset? ToEndOfUtcDay(DateOnly? date) =>
        date is { } value
            ? new DateTimeOffset(value.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc))
            : null;
}
