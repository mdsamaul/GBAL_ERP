using System.Security.Claims;
using GCTL.Core.Identity;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;

namespace GCTL.Data.Identity;

internal sealed class HttpCurrentActorAccessor(IHttpContextAccessor httpContextAccessor)
    : ICurrentActorAccessor
{
    private HttpContext? HttpContext => httpContextAccessor.HttpContext;

    public string? UserId =>
        HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

    public string? IpAddress =>
        HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string CorrelationId =>
        Activity.Current?.TraceId.ToString() ??
        HttpContext?.TraceIdentifier ??
        Guid.NewGuid().ToString("N");
}
