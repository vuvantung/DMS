namespace DMS.Application.Features.Authentication;

public sealed class LoginRequest
{
    public string Username { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public bool RememberMe { get; init; }
}

public sealed class LoginResponse
{
    public Guid UserId { get; init; }

    public string Username { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public Guid CompanyId { get; init; }

    public bool IsSystemAdmin { get; init; }

    public Guid SessionId { get; init; }

    public DateTimeOffset ExpiresAtUtc { get; init; }
}

public sealed class CurrentUserDto
{
    public Guid Id { get; init; }

    public string Username { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string? AvatarUrl { get; init; }

    public Guid CompanyId { get; init; }

    public string? CompanyName { get; init; }

    public Guid BranchId { get; init; }

    public Guid? DepartmentId { get; init; }

    public Guid PositionId { get; init; }

    public bool IsSystemAdmin { get; init; }

    public Guid SessionId { get; init; }

    public IReadOnlyList<string> Permissions { get; init; } = Array.Empty<string>();
}
