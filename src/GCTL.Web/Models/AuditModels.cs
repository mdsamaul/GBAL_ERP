using System.ComponentModel.DataAnnotations;
using GCTL.Core.Auditing;
using GCTL.Core.Pagination;

namespace GCTL.Web.Models;

public sealed class AuditSearchInputModel
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, PageRequest.MaximumPageSize)]
    public int PageSize { get; set; } = PageRequest.DefaultPageSize;

    [StringLength(256)]
    [Display(Name = "Actor user ID")]
    public string? ActorUserId { get; set; }

    [StringLength(100)]
    public string? Action { get; set; }

    [StringLength(100)]
    public string? Module { get; set; }

    [StringLength(256)]
    [Display(Name = "Entity name")]
    public string? EntityName { get; set; }

    [StringLength(256)]
    [Display(Name = "Entity ID")]
    public string? EntityId { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? FromDate { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? ToDate { get; set; }
}

public sealed record AuditListViewModel(
    PaginationResponse<AuditEventSummary> EventsPage,
    AuditSearchInputModel Search);

public sealed record AuditDetailsViewModel(AuditEventSummary AuditEvent);
