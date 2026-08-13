namespace DMS.Domain.Entities;

/// <summary>
/// Maps a position to a department so it appears when assigning users to that department.
/// </summary>
public class PositionDepartment
{
    public Guid PositionId { get; set; }

    public Guid DepartmentId { get; set; }

    public Position Position { get; set; } = null!;

    public Department Department { get; set; } = null!;
}
