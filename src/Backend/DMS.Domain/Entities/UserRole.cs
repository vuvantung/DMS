using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Many-to-many assignment of Roles to Users.
/// </summary>
public class UserRole : AuditableEntity
{
    public Guid UserId { get; set; }

    public Guid RoleId { get; set; }

    public User User { get; set; } = null!;

    public Role Role { get; set; } = null!;
}
