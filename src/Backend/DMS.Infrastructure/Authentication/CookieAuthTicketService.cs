using System.Security.Claims;
using DMS.Application.Abstractions;
using DMS.Domain.Constants;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

namespace DMS.Infrastructure.Authentication;

public sealed class CookieAuthTicketService : IAuthTicketService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CookieAuthTicketService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task SignInAsync(AuthTicket ticket, CancellationToken cancellationToken)
    {
        var httpContext = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("HTTP context is not available.");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, ticket.UserId.ToString()),
            new(ClaimTypes.Name, ticket.Username),
            new(AuthClaimTypes.SessionId, ticket.SessionId.ToString()),
            new(AuthClaimTypes.CompanyId, ticket.CompanyId.ToString()),
            new(AuthClaimTypes.Username, ticket.Username),
            new(AuthClaimTypes.IsSystemAdmin, ticket.IsSystemAdmin ? bool.TrueString : bool.FalseString)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var properties = new AuthenticationProperties
        {
            IsPersistent = ticket.IsPersistent,
            ExpiresUtc = ticket.ExpiresAtUtc,
            AllowRefresh = true
        };

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            properties);
    }

    public async Task SignOutAsync(CancellationToken cancellationToken)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            return;
        }

        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
