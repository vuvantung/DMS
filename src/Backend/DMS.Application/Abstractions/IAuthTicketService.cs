namespace DMS.Application.Abstractions;

public sealed class AuthTicket
{
    public required Guid UserId { get; init; }

    public required Guid SessionId { get; init; }

    public required Guid CompanyId { get; init; }

    public required string Username { get; init; }

    public bool IsSystemAdmin { get; init; }

    public required DateTimeOffset ExpiresAtUtc { get; init; }

    public bool IsPersistent { get; init; }
}

public interface IAuthTicketService
{
    Task SignInAsync(AuthTicket ticket, CancellationToken cancellationToken);

    Task SignOutAsync(CancellationToken cancellationToken);
}
