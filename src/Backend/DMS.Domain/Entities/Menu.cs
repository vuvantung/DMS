using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Navigation menu node. Visibility is determined by MenuPermissions (OR logic).
/// Menus with no MenuPermission rows are treated as always visible to authenticated users.
/// </summary>
public class Menu : AuditableEntity
{
    public Guid FunctionGroupId { get; set; }

    public Guid? ParentMenuId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Path { get; set; }

    public string? Icon { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public FunctionGroup FunctionGroup { get; set; } = null!;

    public Menu? ParentMenu { get; set; }

    public ICollection<Menu> Children { get; set; } = new List<Menu>();

    public ICollection<MenuPermission> MenuPermissions { get; set; } = new List<MenuPermission>();
}
