using DMS.Domain.Common;
using DMS.Domain.Constants;

namespace DMS.Domain.Entities;

/// <summary>
/// Links a Role to a Permission with a Data Scope.
/// </summary>
public class RolePermission : AuditableEntity
{
    public Guid RoleId { get; set; }

    public Guid PermissionId { get; set; }

    public DataScope DataScope { get; set; } = DataScope.Self;

    public Role Role { get; set; } = null!;

    public Permission Permission { get; set; } = null!;
}
