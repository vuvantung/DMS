using System.Security.Claims;
using DMS.Application.Abstractions;
using DMS.Domain.Constants;
using Microsoft.AspNetCore.Http;

namespace DMS.Infrastructure.Authentication;

public sealed class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated =>
        Principal?.Identity?.IsAuthenticated == true;

    public Guid? UserId => ParseGuid(ClaimTypes.NameIdentifier);

    public Guid? SessionId => ParseGuid(AuthClaimTypes.SessionId);

    public Guid? CompanyId => ParseGuid(AuthClaimTypes.CompanyId);

    public string? Username =>
        Principal?.FindFirstValue(AuthClaimTypes.Username)
        ?? Principal?.FindFirstValue(ClaimTypes.Name);

    public bool IsSystemAdmin =>
        string.Equals(
            Principal?.FindFirstValue(AuthClaimTypes.IsSystemAdmin),
            bool.TrueString,
            StringComparison.OrdinalIgnoreCase);

    private Guid? ParseGuid(string claimType)
    {
        var value = Principal?.FindFirstValue(claimType);
        return Guid.TryParse(value, out var id) ? id : null;
    }
}
