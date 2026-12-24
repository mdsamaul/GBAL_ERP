using GCTL.Api.Contracts;
using GCTL.Api.Mapping;
using GCTL.Core.Auditing;
using GCTL.Core.Pagination;
using GCTL.Service.Auditing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GCTL.Api.Controllers;

[ApiController]
[Route("api/audit")]
[Tags("Audit")]
public sealed class AuditController(IAuditQueryService auditQueryService)
    : ApiControllerBase
{
    [Authorize(Policy = "Permission:Audit.View")]
    [HttpGet("{id:guid}")]
    [EndpointName("GetGctlAuditEvent")]
    [EndpointSummary("Get a read-only audit event by its identifier.")]
    [EndpointDescription("Returns safe event metadata; recorded change details contain field names only.")]
    [ProducesResponseType<AuditEventResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AuditEventResponse>> Get(
        Guid id,
        CancellationToken cancellationToken)
    {
        var auditEvent = await auditQueryService.GetByIdAsync(id, cancellationToken);
        return auditEvent is null
            ? NotFound()
            : Ok(ApiResponseMapper.ToResponse(auditEvent));
    }

    [Authorize(Policy = "Permission:Audit.View")]
    [HttpGet]
    [EndpointName("SearchGctlAuditEvents")]
    [EndpointSummary("Search append-only audit events with server-side pagination.")]
    [EndpointDescription("Filters by actor, action, module, entity, and UTC time range; change metadata contains field names only.")]
    [ProducesResponseType<PaginationResponse<AuditEventResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PaginationResponse<AuditEventResponse>>> Search(
        [FromQuery] PaginationQuery page,
        [FromQuery] string? actorUserId,
        [FromQuery] string? action,
        [FromQuery] string? module,
        [FromQuery] string? entityName,
        [FromQuery] string? entityId,
        [FromQuery] DateTimeOffset? fromUtc,
        [FromQuery] DateTimeOffset? toUtc,
        CancellationToken cancellationToken)
    {
        if (fromUtc is { } from && toUtc is { } to && from > to)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid audit date range.",
                detail: "The start date must not be after the end date.");
        }

        var request = page.ToRequest();
        var query = new AuditSearchQuery(
            actorUserId,
            action,
            module,
            entityName,
            entityId,
            fromUtc,
            toUtc);
        var result = await auditQueryService.SearchAsync(query, request, cancellationToken);
        var response = PaginationResponse<AuditEventResponse>.Create(
            request,
            result.Items.Select(ApiResponseMapper.ToResponse),
            result.TotalRecords);
        return Ok(response);
    }
}
