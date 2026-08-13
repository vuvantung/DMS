using DMS.Application.Abstractions;
using DMS.Domain.Constants;
using DMS.Domain.Entities;
using DMS.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DMS.Persistence.Seed;

/// <summary>
/// Development-only bootstrap so the login page can be used immediately.
/// Username: admin / Password: Admin@123
/// </summary>
public static class DevelopmentBootstrapSeeder
{
    public static readonly Guid CompanyId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0001");
    public static readonly Guid BranchId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0002");
    public static readonly Guid DepartmentId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0003");
    public static readonly Guid PositionId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0004");
    public static readonly Guid AdminUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0005");
    public static readonly Guid AdminRoleId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0006");

    public const string AdminUsername = "admin";
    public const string AdminPassword = "Admin@123";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DmsDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DevelopmentBootstrapSeeder");

        await db.Database.MigrateAsync(cancellationToken);

        var existingAdmin = await db.Users
            .FirstOrDefaultAsync(x => x.Username == AdminUsername, cancellationToken);

        if (existingAdmin is not null)
        {
            if (!existingAdmin.IsSystemAdmin)
            {
                existingAdmin.IsSystemAdmin = true;
                await db.SaveChangesAsync(cancellationToken);
                logger.LogInformation(
                    "Development admin '{Username}' flagged as IsSystemAdmin.",
                    AdminUsername);
            }
            else
            {
                logger.LogInformation("Development admin user already exists.");
            }

            return;
        }

        var utcNow = DateTimeOffset.UtcNow;

        if (!await db.Companies.AnyAsync(x => x.Id == CompanyId, cancellationToken))
        {
            db.Companies.Add(new Company
            {
                Id = CompanyId,
                Code = "DMS",
                Name = "DMS Company",
                Description = "Development bootstrap company",
                IsActive = true,
                CreatedAt = utcNow
            });
        }

        if (!await db.Branches.AnyAsync(x => x.Id == BranchId, cancellationToken))
        {
            db.Branches.Add(new Branch
            {
                Id = BranchId,
                CompanyId = CompanyId,
                Code = "HQ",
                Name = "Head Office",
                IsActive = true,
                SortOrder = 1,
                CreatedAt = utcNow
            });
        }

        if (!await db.Departments.AnyAsync(x => x.Id == DepartmentId, cancellationToken))
        {
            db.Departments.Add(new Department
            {
                Id = DepartmentId,
                BranchId = BranchId,
                Code = "IT",
                Name = "IT",
                IsActive = true,
                SortOrder = 1,
                CreatedAt = utcNow
            });
        }

        if (!await db.Positions.AnyAsync(x => x.Id == PositionId, cancellationToken))
        {
            db.Positions.Add(new Position
            {
                Id = PositionId,
                CompanyId = CompanyId,
                Code = "ADMIN",
                Name = "Administrator",
                IsActive = true,
                SortOrder = 1,
                CreatedAt = utcNow
            });

            db.PositionDepartments.Add(new PositionDepartment
            {
                PositionId = PositionId,
                DepartmentId = DepartmentId
            });
        }

        db.Users.Add(new User
        {
            Id = AdminUserId,
            Username = AdminUsername,
            Email = "admin@dms.local",
            FullName = "System Administrator",
            CompanyId = CompanyId,
            BranchId = BranchId,
            DepartmentId = DepartmentId,
            PositionId = PositionId,
            IsActive = true,
            IsLocked = false,
            IsSystemAdmin = true,
            PasswordHash = passwordHasher.HashPassword(AdminPassword),
            CreatedAt = utcNow
        });

        if (!await db.Roles.AnyAsync(x => x.Id == AdminRoleId, cancellationToken))
        {
            db.Roles.Add(new Role
            {
                Id = AdminRoleId,
                CompanyId = CompanyId,
                Code = "ADMIN",
                Name = "Administrator",
                Description = "Development full-access role",
                IsActive = true,
                CreatedAt = utcNow
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        var permissionIds = await db.Permissions
            .AsNoTracking()
            .Where(x => x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var existingRolePermissionIds = await db.RolePermissions
            .AsNoTracking()
            .Where(x => x.RoleId == AdminRoleId)
            .Select(x => x.PermissionId)
            .ToListAsync(cancellationToken);

        foreach (var permissionId in permissionIds.Except(existingRolePermissionIds))
        {
            db.RolePermissions.Add(new RolePermission
            {
                Id = Guid.NewGuid(),
                RoleId = AdminRoleId,
                PermissionId = permissionId,
                DataScope = DataScope.All,
                CreatedAt = utcNow
            });
        }

        if (!await db.UserRoles.AnyAsync(x => x.UserId == AdminUserId && x.RoleId == AdminRoleId, cancellationToken))
        {
            db.UserRoles.Add(new UserRole
            {
                Id = Guid.NewGuid(),
                UserId = AdminUserId,
                RoleId = AdminRoleId,
                CreatedAt = utcNow
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        logger.LogWarning(
            "Development admin seeded. Login with username '{Username}' and password '{Password}'. Change this password in non-dev environments.",
            AdminUsername,
            AdminPassword);
    }
}
