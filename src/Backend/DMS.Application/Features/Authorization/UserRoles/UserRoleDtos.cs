namespace DMS.Application.Features.Authorization.UserRoles;

public sealed class UserRoleDto
{
    public Guid Id { get; init; }

    public Guid UserId { get; init; }

    public Guid RoleId { get; init; }

    public string RoleCode { get; init; } = string.Empty;

    public string RoleName { get; init; } = string.Empty;

    public Guid CompanyId { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }
}

public sealed class AssignUserRoleRequest
{
    public Guid RoleId { get; init; }
}
