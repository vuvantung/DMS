using DMS.Domain.Constants;

namespace DMS.Persistence.Seed;

/// <summary>
/// Stable seed identifiers for Actions and Permissions.
/// </summary>
public static class RbacSeedIds
{
    public static readonly Guid ActionView = Guid.Parse("11111111-1111-1111-1111-111111111001");
    public static readonly Guid ActionAdd = Guid.Parse("11111111-1111-1111-1111-111111111002");
    public static readonly Guid ActionEdit = Guid.Parse("11111111-1111-1111-1111-111111111003");
    public static readonly Guid ActionDelete = Guid.Parse("11111111-1111-1111-1111-111111111004");
    public static readonly Guid ActionExport = Guid.Parse("11111111-1111-1111-1111-111111111005");

    public static readonly DateTimeOffset SeedCreatedAt = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static IReadOnlyList<(Guid Id, string Code, string Name, int SortOrder)> Actions { get; } =
    [
        (ActionView, ActionCodes.View, "View", 1),
        (ActionAdd, ActionCodes.Add, "Add", 2),
        (ActionEdit, ActionCodes.Edit, "Edit", 3),
        (ActionDelete, ActionCodes.Delete, "Delete", 4),
        (ActionExport, ActionCodes.Export, "Export", 5)
    ];

    public static IReadOnlyList<(Guid Id, string Code, string Name, string Module, Guid ActionId)> Permissions { get; } =
        BuildPermissions();

    private static List<(Guid Id, string Code, string Name, string Module, Guid ActionId)> BuildPermissions()
    {
        var list = new List<(Guid Id, string Code, string Name, string Module, Guid ActionId)>();
        var index = 1;

        void AddModule(string module, params (string Code, string Name, Guid ActionId)[] items)
        {
            foreach (var item in items)
            {
                list.Add((
                    Guid.Parse($"22222222-2222-2222-2222-{index:D12}"),
                    item.Code,
                    item.Name,
                    module,
                    item.ActionId));
                index++;
            }
        }

        AddModule("COMPANY",
            (PermissionCodes.CompanyView, "View companies", ActionView),
            (PermissionCodes.CompanyAdd, "Add companies", ActionAdd),
            (PermissionCodes.CompanyEdit, "Edit companies", ActionEdit),
            (PermissionCodes.CompanyDelete, "Delete companies", ActionDelete),
            (PermissionCodes.CompanyExport, "Export companies", ActionExport));

        AddModule("BRANCH",
            (PermissionCodes.BranchView, "View branches", ActionView),
            (PermissionCodes.BranchAdd, "Add branches", ActionAdd),
            (PermissionCodes.BranchEdit, "Edit branches", ActionEdit),
            (PermissionCodes.BranchDelete, "Delete branches", ActionDelete),
            (PermissionCodes.BranchExport, "Export branches", ActionExport));

        AddModule("DEPARTMENT",
            (PermissionCodes.DepartmentView, "View departments", ActionView),
            (PermissionCodes.DepartmentAdd, "Add departments", ActionAdd),
            (PermissionCodes.DepartmentEdit, "Edit departments", ActionEdit),
            (PermissionCodes.DepartmentDelete, "Delete departments", ActionDelete),
            (PermissionCodes.DepartmentExport, "Export departments", ActionExport));

        AddModule("POSITION",
            (PermissionCodes.PositionView, "View positions", ActionView),
            (PermissionCodes.PositionAdd, "Add positions", ActionAdd),
            (PermissionCodes.PositionEdit, "Edit positions", ActionEdit),
            (PermissionCodes.PositionDelete, "Delete positions", ActionDelete),
            (PermissionCodes.PositionExport, "Export positions", ActionExport));

        AddModule("USER",
            (PermissionCodes.UserView, "View users", ActionView),
            (PermissionCodes.UserAdd, "Add users", ActionAdd),
            (PermissionCodes.UserEdit, "Edit users", ActionEdit),
            (PermissionCodes.UserDelete, "Delete users", ActionDelete),
            (PermissionCodes.UserExport, "Export users", ActionExport));

        AddModule("ROLE",
            (PermissionCodes.RoleView, "View roles", ActionView),
            (PermissionCodes.RoleAdd, "Add roles", ActionAdd),
            (PermissionCodes.RoleEdit, "Edit roles", ActionEdit),
            (PermissionCodes.RoleDelete, "Delete roles", ActionDelete),
            (PermissionCodes.RoleExport, "Export roles", ActionExport));

        AddModule("PERMISSION",
            (PermissionCodes.PermissionView, "View permissions", ActionView),
            (PermissionCodes.PermissionExport, "Export permissions", ActionExport));

        AddModule("ACTION",
            (PermissionCodes.ActionView, "View actions", ActionView));

        AddModule("FUNCTION_GROUP",
            (PermissionCodes.FunctionGroupView, "View function groups", ActionView),
            (PermissionCodes.FunctionGroupAdd, "Add function groups", ActionAdd),
            (PermissionCodes.FunctionGroupEdit, "Edit function groups", ActionEdit),
            (PermissionCodes.FunctionGroupDelete, "Delete function groups", ActionDelete),
            (PermissionCodes.FunctionGroupExport, "Export function groups", ActionExport));

        AddModule("MENU",
            (PermissionCodes.MenuView, "View menus", ActionView),
            (PermissionCodes.MenuAdd, "Add menus", ActionAdd),
            (PermissionCodes.MenuEdit, "Edit menus", ActionEdit),
            (PermissionCodes.MenuDelete, "Delete menus", ActionDelete),
            (PermissionCodes.MenuExport, "Export menus", ActionExport));

        return list;
    }
}
