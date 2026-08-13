namespace DMS.Application.Abstractions;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    Guid? UserId { get; }

    Guid? SessionId { get; }

    Guid? CompanyId { get; }

    string? Username { get; }

    /// <summary>
    /// True when the authenticated user is a cross-company system administrator.
    /// </summary>
    bool IsSystemAdmin { get; }
}
