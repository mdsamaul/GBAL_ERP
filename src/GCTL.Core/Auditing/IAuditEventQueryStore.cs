using GCTL.Core.Pagination;

namespace GCTL.Core.Auditing;

public interface IAuditEventQueryStore
{
    Task<PaginationResponse<AuditEventSummary>> SearchAsync(
        AuditSearchQuery query,
        PaginationRequest request,
        CancellationToken cancellationToken);
}
