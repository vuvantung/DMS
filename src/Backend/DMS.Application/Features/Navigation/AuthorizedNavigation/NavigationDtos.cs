namespace DMS.Application.Features.Navigation.AuthorizedNavigation;

public sealed class NavigationMenuDto
{
    public Guid Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string? Path { get; init; }

    public string? Icon { get; init; }

    public int SortOrder { get; init; }

    public IReadOnlyList<NavigationMenuDto> Children { get; init; } = Array.Empty<NavigationMenuDto>();
}

public sealed class NavigationGroupDto
{
    public Guid Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public int SortOrder { get; init; }

    public IReadOnlyList<NavigationMenuDto> Menus { get; init; } = Array.Empty<NavigationMenuDto>();
}
