using DMS.Domain.Common;

namespace DMS.Domain.Entities;

public class User : AuditableEntity
{
    public string Username { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    /// <summary>
    /// Vietnam citizen ID (CCCD/CMND).
    /// </summary>
    public string? CitizenId { get; set; }

    /// <summary>
    /// Avatar image as URL or data URL. Prefer small images.
    /// </summary>
    public string? AvatarUrl { get; set; }

    public Guid CompanyId { get; set; }

    public Guid BranchId { get; set; }

    /// <summary>
    /// Optional. Null means the user is assigned at branch level (no phòng/ban).
    /// </summary>
    public Guid? DepartmentId { get; set; }

    public Guid PositionId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsLocked { get; set; }

    /// <summary>
    /// Cross-company system administrator. Independent of role DataScope.
    /// Only system admins may see and operate across all companies.
    /// </summary>
    public bool IsSystemAdmin { get; set; }

    /// <summary>
    /// ASP.NET Core Identity PasswordHasher output. Never store plain-text passwords.
    /// Null means the user cannot log in until a password is set.
    /// </summary>
    public string? PasswordHash { get; set; }

    public int FailedLoginAttempts { get; set; }

    public DateTimeOffset? LockoutEndUtc { get; set; }

    public DateTimeOffset? LastLoginAtUtc { get; set; }

    public Company Company { get; set; } = null!;

    public Branch Branch { get; set; } = null!;

    public Department? Department { get; set; }

    public Position Position { get; set; } = null!;

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

    public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
}
