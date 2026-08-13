using DMS.Domain.Common;

namespace DMS.Domain.Entities;

public class Department : AuditableEntity
{
    public Guid BranchId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display priority within the parent branch (lower = higher priority).
    /// </summary>
    public int SortOrder { get; set; }

    public Branch Branch { get; set; } = null!;

    public ICollection<PositionDepartment> PositionDepartments { get; set; } = new List<PositionDepartment>();

    public ICollection<User> Users { get; set; } = new List<User>();
}
