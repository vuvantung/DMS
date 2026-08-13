namespace DMS.Application.Features.Navigation.Menus;

public sealed class MenuDto
{
    public Guid Id { get; init; }

    public Guid FunctionGroupId { get; init; }

    public string FunctionGroupName { get; init; } = string.Empty;

    public Guid? ParentMenuId { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? Path { get; init; }

    public string? Icon { get; init; }

    public int SortOrder { get; init; }

    public bool IsActive { get; init; }

    public IReadOnlyList<Guid>? PermissionIds { get; init; }

    public IReadOnlyList<string>? PermissionCodes { get; init; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }
}

public sealed class CreateMenuRequest
{
    public Guid FunctionGroupId { get; init; }

    public Guid? ParentMenuId { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? Path { get; init; }

    public string? Icon { get; init; }

    public int SortOrder { get; init; }

    public bool IsActive { get; init; } = true;
}

/// <summary>
/// FunctionGroupId is immutable after create and is not accepted on update.
/// </summary>
public sealed class UpdateMenuRequest
{
    public Guid? ParentMenuId { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? Path { get; init; }

    public string? Icon { get; init; }

    public int SortOrder { get; init; }

    public bool IsActive { get; init; }
}
