using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Catalog of permission actions (VIEW, ADD, EDIT, DELETE, EXPORT, ...).
/// Seeded system data; not company-specific.
/// </summary>
public class ActionDefinition : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
}
