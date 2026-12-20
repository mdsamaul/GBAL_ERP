using GCTL.Core.Auditing;
using GCTL.Core.Pagination;

namespace GCTL.Service.Auditing;

public interface IAuditQueryService
{
    Task<PaginationResponse<AuditEventSummary>> SearchAsync(
        AuditSearchQuery query,
        PaginationRequest request,
        CancellationToken cancellationToken);
}
