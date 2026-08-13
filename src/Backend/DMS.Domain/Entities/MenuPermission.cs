using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Links a Menu to a Permission. A menu is authorized if the user has
/// at least one of its linked permissions (OR).
/// </summary>
public class MenuPermission : AuditableEntity
{
    public Guid MenuId { get; set; }

    public Guid PermissionId { get; set; }

    public Menu Menu { get; set; } = null!;

    public Permission Permission { get; set; } = null!;
}
