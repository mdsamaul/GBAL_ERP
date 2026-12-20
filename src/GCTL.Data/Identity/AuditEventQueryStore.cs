using GCTL.Core.Auditing;
using GCTL.Core.Pagination;
using GCTL.Data.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GCTL.Data.Identity;

internal sealed class AuditEventQueryStore(ApplicationDbContext dbContext)
    : IAuditEventQueryStore
{
    public Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.AuditEvents
            .AsNoTracking()
            .Where(auditEvent => auditEvent.Id == id)
            .Select(auditEvent => new AuditEventSummary(
                auditEvent.Id,
                auditEvent.ActorUserId,
                auditEvent.Action,
                auditEvent.Module,
                auditEvent.EntityName,
                auditEvent.EntityId,
                auditEvent.TimestampUtc,
                auditEvent.CorrelationId,
                auditEvent.IpAddress,
                auditEvent.ChangeMetadata))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<PaginationResponse<AuditEventSummary>> SearchAsync(
        AuditSearchQuery query,
        PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var events = dbContext.AuditEvents.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.ActorUserId))
        {
            events = events.Where(auditEvent => auditEvent.ActorUserId == query.ActorUserId);
        }

        if (!string.IsNullOrWhiteSpace(query.Action))
        {
            events = events.Where(auditEvent => auditEvent.Action == query.Action);
        }

        if (!string.IsNullOrWhiteSpace(query.Module))
        {
            events = events.Where(auditEvent => auditEvent.Module == query.Module);
        }

        if (!string.IsNullOrWhiteSpace(query.EntityName))
        {
            events = events.Where(auditEvent => auditEvent.EntityName == query.EntityName);
        }

        if (!string.IsNullOrWhiteSpace(query.EntityId))
        {
            events = events.Where(auditEvent => auditEvent.EntityId == query.EntityId);
        }

        if (query.FromUtc is { } fromUtc)
        {
            events = events.Where(auditEvent => auditEvent.TimestampUtc >= fromUtc);
        }

        if (query.ToUtc is { } toUtc)
        {
            events = events.Where(auditEvent => auditEvent.TimestampUtc <= toUtc);
        }

        var total = await events.LongCountAsync(cancellationToken);
        var items = await events
            .OrderByDescending(auditEvent => auditEvent.TimestampUtc)
            .ThenByDescending(auditEvent => auditEvent.Id)
            .Skip(request.Offset)
            .Take(request.PageSize)
            .Select(auditEvent => new AuditEventSummary(
                auditEvent.Id,
                auditEvent.ActorUserId,
                auditEvent.Action,
                auditEvent.Module,
                auditEvent.EntityName,
                auditEvent.EntityId,
                auditEvent.TimestampUtc,
                auditEvent.CorrelationId,
                auditEvent.IpAddress,
                auditEvent.ChangeMetadata))
            .ToListAsync(cancellationToken);

        return PaginationResponse<AuditEventSummary>.Create(request, items, total);
    }
}
