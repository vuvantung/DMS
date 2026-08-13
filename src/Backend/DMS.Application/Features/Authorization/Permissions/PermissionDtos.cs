namespace DMS.Application.Features.Authorization.Permissions;

public sealed class PermissionDto
{
    public Guid Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string Module { get; init; } = string.Empty;

    public Guid ActionId { get; init; }

    public string ActionCode { get; init; } = string.Empty;

    public string ActionName { get; init; } = string.Empty;

    public string? Description { get; init; }

    public bool IsActive { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }
}
