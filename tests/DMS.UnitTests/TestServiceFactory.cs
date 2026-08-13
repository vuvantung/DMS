using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Application.Features.Authentication;
using DMS.Application.Features.Authorization.PermissionEvaluation;
using DMS.Application.Features.Users;
using DMS.Infrastructure.Authentication;
using DMS.Persistence.DbContexts;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DMS.UnitTests;

internal static class TestServiceFactory
{
    public static UserService CreateUserService(DmsDbContext dbContext)
    {
        var auth = CreateAuthenticationService(dbContext);
        return new UserService(
            dbContext,
            new OrganizationHierarchyValidator(dbContext),
            new AspNetPasswordHasher(),
            auth,
            new UnrestrictedCompanyAccessScope(),
            Options.Create(new AuthenticationOptions()));
    }

    public static AuthenticationService CreateAuthenticationService(
        DmsDbContext dbContext,
        ICurrentUser? currentUser = null,
        IAuthTicketService? ticketService = null)
    {
        return new AuthenticationService(
            dbContext,
            new AspNetPasswordHasher(),
            ticketService ?? new NoOpAuthTicketService(),
            currentUser ?? new FakeCurrentUser(),
            new PermissionEvaluator(dbContext),
            Options.Create(new AuthenticationOptions()),
            NullLogger<AuthenticationService>.Instance);
    }
}

internal sealed class NoOpAuthTicketService : IAuthTicketService
{
    public Task SignInAsync(AuthTicket ticket, CancellationToken cancellationToken) => Task.CompletedTask;

    public Task SignOutAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

internal sealed class FakeCurrentUser : ICurrentUser
{
    public bool IsAuthenticated { get; set; }

    public Guid? UserId { get; set; }

    public Guid? SessionId { get; set; }

    public Guid? CompanyId { get; set; }

    public string? Username { get; set; }

    public bool IsSystemAdmin { get; set; }
}
