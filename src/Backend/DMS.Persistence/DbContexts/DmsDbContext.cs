using DMS.Application.Abstractions;
using DMS.Domain.Entities;
using DMS.Persistence.Seed;
using Microsoft.EntityFrameworkCore;

namespace DMS.Persistence.DbContexts;

public sealed class DmsDbContext : DbContext, IDmsDbContext
{
    public DmsDbContext(DbContextOptions<DmsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Branch> Branches => Set<Branch>();

    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Position> Positions => Set<Position>();

    public DbSet<PositionBranch> PositionBranches => Set<PositionBranch>();

    public DbSet<PositionDepartment> PositionDepartments => Set<PositionDepartment>();

    public DbSet<User> Users => Set<User>();

    public DbSet<ActionDefinition> Actions => Set<ActionDefinition>();

    public DbSet<Permission> Permissions => Set<Permission>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<FunctionGroup> FunctionGroups => Set<FunctionGroup>();

    public DbSet<Menu> Menus => Set<Menu>();

    public DbSet<MenuPermission> MenuPermissions => Set<MenuPermission>();

    public DbSet<UserSession> UserSessions => Set<UserSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DmsDbContext).Assembly);
        SeedRbacCatalog(modelBuilder);
        SeedNavigationCatalog(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    private static void SeedRbacCatalog(ModelBuilder modelBuilder)
    {
        var createdAt = RbacSeedIds.SeedCreatedAt;

        modelBuilder.Entity<ActionDefinition>().HasData(
            RbacSeedIds.Actions.Select(x => new ActionDefinition
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Description = $"{x.Name} action",
                SortOrder = x.SortOrder,
                IsActive = true,
                CreatedAt = createdAt,
                CreatedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            }).ToArray());

        modelBuilder.Entity<Permission>().HasData(
            RbacSeedIds.Permissions.Select(x => new Permission
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Module = x.Module,
                ActionId = x.ActionId,
                Description = x.Name,
                IsActive = true,
                CreatedAt = createdAt,
                CreatedBy = null,
                UpdatedAt = null,
                UpdatedBy = null
            }).ToArray());
    }

    private static void SeedNavigationCatalog(ModelBuilder modelBuilder)
    {
        var createdAt = NavigationSeedIds.SeedCreatedAt;

        modelBuilder.Entity<FunctionGroup>().HasData(
            NavigationSeedIds.FunctionGroups.Select(x => new FunctionGroup
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Description = x.Name,
                SortOrder = x.SortOrder,
                IsActive = true,
                CreatedAt = createdAt
            }).ToArray());

        modelBuilder.Entity<Menu>().HasData(
            NavigationSeedIds.Menus.Select(x => new Menu
            {
                Id = x.Id,
                FunctionGroupId = x.FunctionGroupId,
                ParentMenuId = null,
                Code = x.Code,
                Name = x.Name,
                Path = x.Path,
                Icon = x.Icon,
                SortOrder = x.SortOrder,
                IsActive = true,
                CreatedAt = createdAt
            }).ToArray());

        var permissionIdsByCode = RbacSeedIds.Permissions
            .ToDictionary(x => x.Code, x => x.Id);

        modelBuilder.Entity<MenuPermission>().HasData(
            NavigationSeedIds.MenuPermissionLinks.Select(x => new MenuPermission
            {
                Id = x.Id,
                MenuId = x.MenuId,
                PermissionId = permissionIdsByCode[x.PermissionCode],
                CreatedAt = createdAt
            }).ToArray());
    }
}
