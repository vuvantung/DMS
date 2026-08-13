using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Revocable authentication session. Cookie auth carries SessionId; logout/password
/// change/account disable should revoke related sessions.
/// </summary>
public class UserSession : AuditableEntity
{
    public Guid UserId { get; set; }

    /// <summary>
    /// Opaque session identifier placed in the authentication cookie claims.
    /// </summary>
    public Guid SessionToken { get; set; }

    public DateTimeOffset ExpiresAtUtc { get; set; }

    public DateTimeOffset? RevokedAtUtc { get; set; }

    public string? RevokedReason { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public DateTimeOffset? LastSeenAtUtc { get; set; }

    public User User { get; set; } = null!;

    public bool IsActive(DateTimeOffset utcNow) =>
        RevokedAtUtc is null && ExpiresAtUtc > utcNow;
}
