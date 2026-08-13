using DMS.Application.Features.Authentication;

namespace DMS.Api.Middleware;

public sealed class SessionValidationMiddleware
{
    private readonly RequestDelegate _next;

    public SessionValidationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuthenticationService authenticationService)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            var isAuthEndpoint = path.StartsWith("/api/auth/", StringComparison.OrdinalIgnoreCase);

            if (!isAuthEndpoint || path.EndsWith("/me", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/logout", StringComparison.OrdinalIgnoreCase))
            {
                var result = await authenticationService.ValidateActiveSessionAsync(context.RequestAborted);
                if (result.IsFailure)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new { message = result.Error });
                    return;
                }
            }
        }

        await _next(context);
    }
}
