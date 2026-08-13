using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Application.Features.Authentication;
using DMS.Domain.Constants;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DMS.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.Configure<AuthenticationOptions>(
            configuration.GetSection(AuthenticationOptions.SectionName));

        services.AddHttpContextAccessor();
        services.AddScoped<IPasswordHasher, Authentication.AspNetPasswordHasher>();
        services.AddScoped<IAuthTicketService, Authentication.CookieAuthTicketService>();
        services.AddScoped<ICurrentUser, Authentication.HttpCurrentUser>();

        var authOptions = configuration
            .GetSection(AuthenticationOptions.SectionName)
            .Get<AuthenticationOptions>() ?? new AuthenticationOptions();

        // Vite serves HTTP; HTTPS API + SameAsRequest marks cookies Secure and the browser drops them.
        var cookieSecurePolicy = environment.IsDevelopment()
            ? CookieSecurePolicy.None
            : CookieSecurePolicy.Always;

        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = AuthConstants.CookieName;
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = cookieSecurePolicy;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.SlidingExpiration = true;
                // Upper bound for sliding refresh; absolute expiry comes from SignIn ExpiresUtc.
                options.ExpireTimeSpan = TimeSpan.FromDays(
                    Math.Max(1, authOptions.RememberMeDurationDays));
                options.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return Task.CompletedTask;
                    },
                    OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        services.AddAntiforgery(options =>
        {
            options.HeaderName = AuthConstants.AntiforgeryHeaderName;
            options.Cookie.Name = AuthConstants.AntiforgeryCookieName;
            options.Cookie.HttpOnly = false; // SPA must read token for X-XSRF-TOKEN header
            options.Cookie.SecurePolicy = cookieSecurePolicy;
            options.Cookie.SameSite = SameSiteMode.Lax;
        });

        return services;
    }
}
