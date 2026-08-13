using DMS.Domain.Common;

namespace DMS.Domain.Entities;

/// <summary>
/// Company-scoped job title catalog. Not part of the org tree.
/// Visibility for user assignment is controlled by branch/department mappings.
/// </summary>
public class Position : AuditableEntity
{
    public Guid CompanyId { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display priority within the company catalog (lower = higher priority).
    /// </summary>
    public int SortOrder { get; set; }

    public Company Company { get; set; } = null!;

    public ICollection<PositionBranch> PositionBranches { get; set; } = new List<PositionBranch>();

    public ICollection<PositionDepartment> PositionDepartments { get; set; } = new List<PositionDepartment>();

    public ICollection<User> Users { get; set; } = new List<User>();
}
