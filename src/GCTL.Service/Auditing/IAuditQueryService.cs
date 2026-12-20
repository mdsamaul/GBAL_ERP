using GCTL.Core.Auditing;
using GCTL.Core.Pagination;

namespace GCTL.Service.Auditing;

public interface IAuditQueryService
{
    Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PaginationResponse<AuditEventSummary>> SearchAsync(
        AuditSearchQuery query,
        PaginationRequest request,
        CancellationToken cancellationToken);
}
