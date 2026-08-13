using DMS.Domain.Constants;

namespace DMS.Application.Features.Authorization.RolePermissions;

public sealed class RolePermissionDto
{
    public Guid Id { get; init; }

    public Guid RoleId { get; init; }

    public Guid PermissionId { get; init; }

    public string PermissionCode { get; init; } = string.Empty;

    public string PermissionName { get; init; } = string.Empty;

    public DataScope DataScope { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }
}

public sealed class AssignRolePermissionRequest
{
    public Guid PermissionId { get; init; }

    public DataScope DataScope { get; init; }
}

public sealed class UpdateRolePermissionScopeRequest
{
    public DataScope DataScope { get; init; }
}
