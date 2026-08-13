using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// System permission catalog entry (e.g. USER_VIEW).
/// Codes are stable machine-readable identifiers.
/// </summary>
public class Permission : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Module { get; set; } = string.Empty;

    public Guid ActionId { get; set; }

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ActionDefinition Action { get; set; } = null!;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
