using DMS.Domain.Common;

namespace DMS.Application.Common;

public static class AuditHelper
{
    public static void SetCreated(AuditableEntity entity, DateTimeOffset utcNow)
    {
        entity.Id = entity.Id == Guid.Empty ? Guid.NewGuid() : entity.Id;
        entity.CreatedAt = utcNow;
        // CreatedBy remains null until Authentication provides the current user.
        entity.CreatedBy = null;
        entity.UpdatedAt = null;
        entity.UpdatedBy = null;
    }

    public static void SetUpdated(AuditableEntity entity, DateTimeOffset utcNow)
    {
        entity.UpdatedAt = utcNow;
        // UpdatedBy remains null until Authentication provides the current user.
        entity.UpdatedBy = null;
    }
}
