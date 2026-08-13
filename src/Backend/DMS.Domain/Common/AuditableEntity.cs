namespace DMS.Domain.Common;

public abstract class AuditableEntity : IEntity
{
    public Guid Id { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// Authenticated actor id. Null until Authentication is implemented.
    /// </summary>
    public Guid? CreatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>
    /// Authenticated actor id. Null until Authentication is implemented.
    /// </summary>
    public Guid? UpdatedBy { get; set; }
}
