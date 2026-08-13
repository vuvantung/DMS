using DMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Abstractions;

public interface IDmsDbContext
{
    DbSet<Company> Companies { get; }

    DbSet<Branch> Branches { get; }

    DbSet<Department> Departments { get; }

    DbSet<Position> Positions { get; }

    DbSet<PositionBranch> PositionBranches { get; }

    DbSet<PositionDepartment> PositionDepartments { get; }

    DbSet<User> Users { get; }

    DbSet<ActionDefinition> Actions { get; }

    DbSet<Permission> Permissions { get; }

    DbSet<Role> Roles { get; }

    DbSet<RolePermission> RolePermissions { get; }

    DbSet<UserRole> UserRoles { get; }

    DbSet<FunctionGroup> FunctionGroups { get; }

    DbSet<Menu> Menus { get; }

    DbSet<MenuPermission> MenuPermissions { get; }

    DbSet<UserSession> UserSessions { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
