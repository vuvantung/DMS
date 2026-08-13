namespace DMS.Application.Features.Users;

public sealed class UserDto
{
    public Guid Id { get; init; }

    public string Username { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public Guid CompanyId { get; init; }

    public string? CompanyName { get; init; }

    public Guid BranchId { get; init; }

    public string? BranchName { get; init; }

    public Guid? DepartmentId { get; init; }

    public string? DepartmentName { get; init; }

    public Guid PositionId { get; init; }

    public string? PositionName { get; init; }

    public bool IsActive { get; init; }

    public bool IsLocked { get; init; }

    public bool IsSystemAdmin { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }
}

public sealed class CreateUserRequest
{
    public string Username { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public Guid CompanyId { get; init; }

    public Guid BranchId { get; init; }

    public Guid? DepartmentId { get; init; }

    public Guid PositionId { get; init; }

    public bool IsActive { get; init; } = true;

    /// <summary>
    /// Optional initial password. Never returned by APIs. Hashed with Identity PasswordHasher.
    /// </summary>
    public string? Password { get; init; }
}

public sealed class UpdateUserRequest
{
    public string Username { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public Guid CompanyId { get; init; }

    public Guid BranchId { get; init; }

    public Guid? DepartmentId { get; init; }

    public Guid PositionId { get; init; }

    public bool IsActive { get; init; }

    public bool IsLocked { get; init; }
}
