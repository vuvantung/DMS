namespace DMS.Domain.Entities;

/// <summary>
/// Maps a position to a branch so it appears when assigning users at that branch
/// (without a department). Does not cascade to departments under the branch.
/// </summary>
public class PositionBranch
{
    public Guid PositionId { get; set; }

    public Guid BranchId { get; set; }

    public Position Position { get; set; } = null!;

    public Branch Branch { get; set; } = null!;
}
