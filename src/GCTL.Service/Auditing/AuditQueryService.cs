using GCTL.Core.Auditing;
using GCTL.Core.Pagination;

namespace GCTL.Service.Auditing;

internal sealed class AuditQueryService(IAuditEventQueryStore store)
    : IAuditQueryService
{
    public Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        store.GetByIdAsync(id, cancellationToken);

    public Task<PaginationResponse<AuditEventSummary>> SearchAsync(
        AuditSearchQuery query,
        PaginationRequest request,
        CancellationToken cancellationToken)
    {
        if (query.FromUtc > query.ToUtc)
        {
            throw new ArgumentException("The audit start date must not be after the end date.", nameof(query));
        }

        return store.SearchAsync(query, request, cancellationToken);
    }
}
