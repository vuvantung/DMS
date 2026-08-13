namespace DMS.Application.Features.Navigation.MenuPermissions;

public sealed class MenuPermissionDto
{
    public Guid Id { get; init; }

    public Guid MenuId { get; init; }

    public Guid PermissionId { get; init; }

    public string PermissionCode { get; init; } = string.Empty;

    public string PermissionName { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }
}

public sealed class AssignMenuPermissionRequest
{
    public Guid PermissionId { get; init; }
}
