using GCTL.Core.Pagination;

namespace GCTL.Core.Auditing;

public interface IAuditEventQueryStore
{
    Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PaginationResponse<AuditEventSummary>> SearchAsync(
        AuditSearchQuery query,
        PaginationRequest request,
        CancellationToken cancellationToken);
}
