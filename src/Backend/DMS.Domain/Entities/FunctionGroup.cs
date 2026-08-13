using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Logical grouping of menus (e.g. Organization, Authorization).
/// Display labels may be localized in the UI; Code is the stable identifier.
/// </summary>
public class FunctionGroup : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Menu> Menus { get; set; } = new List<Menu>();
}
