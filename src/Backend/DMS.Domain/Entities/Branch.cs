using DMS.Domain.Common;

namespace DMS.Domain.Entities;

public class Branch : AuditableEntity
{
    public Guid CompanyId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display priority within the parent company (lower = higher priority).
    /// </summary>
    public int SortOrder { get; set; }

    public Company Company { get; set; } = null!;

    public ICollection<Department> Departments { get; set; } = new List<Department>();

    public ICollection<PositionBranch> PositionBranches { get; set; } = new List<PositionBranch>();

    public ICollection<User> Users { get; set; } = new List<User>();
}
