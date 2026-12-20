using GCTL.Api.Contracts;
using GCTL.Api.Endpoints;
using GCTL.Core.Auditing;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;
using GCTL.Service.Auditing;
using GCTL.Service.Identity;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GCTL.Api.Endpoints;

internal static class AuditEndpoints
{
    public static IEndpointRouteBuilder MapAuditEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/audit", SearchAsync)
            .WithTags("Audit")
            .RequireAuthorization(PermissionPolicyProvider.For("Audit.View"))
            .WithName("SearchGctlAuditEvents")
            .WithSummary("Search append-only audit events with server-side pagination.")
            .WithDescription("Filters by actor, action, module, entity, and UTC time range; change metadata contains field names only.")
            .Produces<PaginationResponse<AuditEventResponse>>()
            .Produces(StatusCodes.Status403Forbidden);
        return endpoints;
    }

    private static async Task<Results<Ok<PaginationResponse<AuditEventResponse>>, ProblemHttpResult>> SearchAsync(
        [AsParameters] PaginationQuery page,
        string? actorUserId,
        string? action,
        string? module,
        string? entityName,
        string? entityId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        IAuditQueryService service,
        CancellationToken cancellationToken)
    {
        if (fromUtc is { } from && toUtc is { } to && from > to)
        {
            return TypedResults.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid audit date range.",
                detail: "The start date must not be after the end date.");
        }

        var request = page.ToRequest();
        var search = new AuditSearchQuery(
            actorUserId,
            action,
            module,
            entityName,
            entityId,
            fromUtc,
            toUtc);
        var response = await service.SearchAsync(search, request, cancellationToken);
        var result = PaginationResponse<AuditEventResponse>.Create(
            request,
            response.Items.Select(ApiResponseMapper.ToResponse),
            response.TotalRecords);
        return TypedResults.Ok(result);
    }
}
