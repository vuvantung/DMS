using DMS.Domain.Constants;

namespace DMS.Persistence.Seed;

/// <summary>
/// Stable seed identifiers for Function Groups, Menus, and MenuPermissions.
/// </summary>
public static class NavigationSeedIds
{
    public static readonly DateTimeOffset SeedCreatedAt = RbacSeedIds.SeedCreatedAt;

    public static readonly Guid GroupHome = Guid.Parse("33333333-3333-3333-3333-333333333001");
    public static readonly Guid GroupOrganization = Guid.Parse("33333333-3333-3333-3333-333333333002");
    public static readonly Guid GroupIdentity = Guid.Parse("33333333-3333-3333-3333-333333333003");
    public static readonly Guid GroupAuthorization = Guid.Parse("33333333-3333-3333-3333-333333333004");
    public static readonly Guid GroupNavigation = Guid.Parse("33333333-3333-3333-3333-333333333005");

    public static readonly Guid MenuHome = Guid.Parse("44444444-4444-4444-4444-444444444001");
    public static readonly Guid MenuOrganization = Guid.Parse("44444444-4444-4444-4444-444444444002");
    public static readonly Guid MenuPositions = Guid.Parse("44444444-4444-4444-4444-444444444009");
    public static readonly Guid MenuUsers = Guid.Parse("44444444-4444-4444-4444-444444444003");
    public static readonly Guid MenuRoles = Guid.Parse("44444444-4444-4444-4444-444444444004");
    public static readonly Guid MenuPermissionsPage = Guid.Parse("44444444-4444-4444-4444-444444444005");
    public static readonly Guid MenuFunctionGroups = Guid.Parse("44444444-4444-4444-4444-444444444006");
    public static readonly Guid MenuMenus = Guid.Parse("44444444-4444-4444-4444-444444444007");
    public static readonly Guid MenuPersonalProfile = Guid.Parse("44444444-4444-4444-4444-444444444008");

    public static IReadOnlyList<(Guid Id, string Code, string Name, int SortOrder)> FunctionGroups { get; } =
    [
        (GroupHome, "HOME", "Home", 1),
        (GroupOrganization, "ORGANIZATION", "Organization", 2),
        (GroupIdentity, "IDENTITY", "Identity", 3),
        (GroupAuthorization, "AUTHORIZATION", "Authorization", 4),
        (GroupNavigation, "NAVIGATION", "Navigation", 5)
    ];

    public static IReadOnlyList<(
        Guid Id,
        Guid FunctionGroupId,
        string Code,
        string Name,
        string? Path,
        string? Icon,
        int SortOrder)> Menus { get; } =
    [
        (MenuHome, GroupHome, "HOME", "Home", "/", "Home", 1),
        (MenuOrganization, GroupOrganization, "ORGANIZATION", "Organization", "/organization", "AccountTree", 1),
        (MenuPositions, GroupOrganization, "POSITIONS", "Positions", "/positions", "Work", 2),
        (MenuUsers, GroupIdentity, "USERS", "Users", "/users", "People", 1),
        (MenuPersonalProfile, GroupIdentity, "PERSONAL_PROFILE", "Personal Profile", "/profile", "Badge", 2),
        (MenuRoles, GroupAuthorization, "ROLES", "Roles", "/roles", "Security", 1),
        (MenuPermissionsPage, GroupAuthorization, "PERMISSIONS", "Permissions", "/permissions", "Key", 2),
        (MenuFunctionGroups, GroupNavigation, "FUNCTION_GROUPS", "Function Groups", "/function-groups", "Category", 1),
        (MenuMenus, GroupNavigation, "MENUS", "Menus", "/menus", "Menu", 2)
    ];

    /// <summary>
    /// Menu → Permission links. Home has no required permission (always visible).
    /// </summary>
    public static IReadOnlyList<(Guid Id, Guid MenuId, string PermissionCode)> MenuPermissionLinks { get; } =
    [
        (Guid.Parse("55555555-5555-5555-5555-555555555001"), MenuOrganization, PermissionCodes.CompanyView),
        (Guid.Parse("55555555-5555-5555-5555-555555555007"), MenuPositions, PermissionCodes.PositionView),
        (Guid.Parse("55555555-5555-5555-5555-555555555002"), MenuUsers, PermissionCodes.UserView),
        (Guid.Parse("55555555-5555-5555-5555-555555555003"), MenuRoles, PermissionCodes.RoleView),
        (Guid.Parse("55555555-5555-5555-5555-555555555004"), MenuPermissionsPage, PermissionCodes.PermissionView),
        (Guid.Parse("55555555-5555-5555-5555-555555555005"), MenuFunctionGroups, PermissionCodes.FunctionGroupView),
        (Guid.Parse("55555555-5555-5555-5555-555555555006"), MenuMenus, PermissionCodes.MenuView)
    ];
}
