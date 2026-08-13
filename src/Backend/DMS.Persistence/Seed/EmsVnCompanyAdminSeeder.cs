using DMS.Application.Abstractions;
using DMS.Domain.Constants;
using DMS.Domain.Entities;
using DMS.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DMS.Persistence.Seed;

/// <summary>
/// Development seed: company-scoped admin for EMS VN.
/// Username: admin_ems / Password: Admin@123
/// Assigned to existing branch TTCNTT (TT CNTT), no department.
/// Permissions use DataScope.Company (not All).
/// </summary>
public static class EmsVnCompanyAdminSeeder
{
    public static readonly Guid PositionId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0004");
    public static readonly Guid AdminUserId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0005");
    public static readonly Guid AdminRoleId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0006");

    /// <summary>Legacy seed artifacts to remove when unused.</summary>
    private static readonly Guid LegacySeedBranchId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0002");
    private static readonly Guid LegacySeedDepartmentId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0003");

    public const string CompanyCode = "EMSVN";
    public const string PreferredBranchCode = "TTCNTT";
    public const string AdminUsername = "admin_ems";
    public const string AdminPassword = "Admin@123";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DmsDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("EmsVnCompanyAdminSeeder");

        var utcNow = DateTimeOffset.UtcNow;

        var company = await ResolveEmsVnCompanyAsync(db, cancellationToken);
        if (company is null)
        {
            logger.LogWarning(
                "EMS VN company was not found. Skip seeding '{Username}'.",
                AdminUsername);
            return;
        }

        var branch = await ResolveTtCnttBranchAsync(db, company.Id, cancellationToken);
        if (branch is null)
        {
            logger.LogWarning(
                "Branch '{BranchCode}' was not found under EMS VN. Skip seeding '{Username}'.",
                PreferredBranchCode,
                AdminUsername);
            return;
        }

        var position = await EnsureAdminPositionForBranchAsync(
            db,
            company.Id,
            branch.Id,
            utcNow,
            cancellationToken);

        if (!await db.Roles.AnyAsync(
                x => x.Id == AdminRoleId || (x.CompanyId == company.Id && x.Code == "ADMIN_EMS"),
                cancellationToken))
        {
            db.Roles.Add(new Role
            {
                Id = AdminRoleId,
                CompanyId = company.Id,
                Code = "ADMIN_EMS",
                Name = "EMS VN Administrator",
                Description = "Company-scoped admin for EMS VN catalogs",
                IsActive = true,
                CreatedAt = utcNow
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        var roleId = await db.Roles
            .Where(x => x.Id == AdminRoleId || (x.CompanyId == company.Id && x.Code == "ADMIN_EMS"))
            .Select(x => x.Id)
            .FirstAsync(cancellationToken);

        await SyncCompanyAdminRolePermissionsAsync(db, company.Id, utcNow, cancellationToken);

        var existingUser = await db.Users
            .FirstOrDefaultAsync(x => x.Username == AdminUsername, cancellationToken);

        if (existingUser is not null)
        {
            existingUser.IsSystemAdmin = false;
            existingUser.CompanyId = company.Id;
            existingUser.BranchId = branch.Id;
            existingUser.DepartmentId = null;
            existingUser.PositionId = position.Id;
            await db.SaveChangesAsync(cancellationToken);

            await TryRemoveLegacySeedOrgAsync(db, logger, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "EMS VN company admin '{Username}' updated to branch '{BranchCode}' with no department.",
                AdminUsername,
                branch.Code);
            return;
        }

        db.Users.Add(new User
        {
            Id = AdminUserId,
            Username = AdminUsername,
            Email = "admin_ems@emsvn.local",
            FullName = "EMS VN Administrator",
            CompanyId = company.Id,
            BranchId = branch.Id,
            DepartmentId = null,
            PositionId = position.Id,
            IsActive = true,
            IsLocked = false,
            IsSystemAdmin = false,
            PasswordHash = passwordHasher.HashPassword(AdminPassword),
            CreatedAt = utcNow
        });

        db.UserRoles.Add(new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = AdminUserId,
            RoleId = roleId,
            CreatedAt = utcNow
        });

        await db.SaveChangesAsync(cancellationToken);

        await TryRemoveLegacySeedOrgAsync(db, logger, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogWarning(
            "EMS VN company admin seeded. Login with username '{Username}' and password '{Password}'. Branch={BranchCode}, no department.",
            AdminUsername,
            AdminPassword,
            branch.Code);
    }

    private static async Task<Company?> ResolveEmsVnCompanyAsync(
        DmsDbContext db,
        CancellationToken cancellationToken)
    {
        return await db.Companies.FirstOrDefaultAsync(
            x => x.Code == CompanyCode
                 || x.Code == "EMS"
                 || x.Name == "EMS VN",
            cancellationToken);
    }

    private static async Task<Branch?> ResolveTtCnttBranchAsync(
        DmsDbContext db,
        Guid companyId,
        CancellationToken cancellationToken)
    {
        return await db.Branches.FirstOrDefaultAsync(
            x => x.CompanyId == companyId
                 && (x.Code == PreferredBranchCode
                     || x.Code == "TT CNTT"
                     || x.Name == "TT CNTT"
                     || x.Name == "TTCNTT"),
            cancellationToken);
    }

    private static async Task<Position> EnsureAdminPositionForBranchAsync(
        DmsDbContext db,
        Guid companyId,
        Guid branchId,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken)
    {
        var position = await db.Positions
            .Include(x => x.PositionBranches)
            .Include(x => x.PositionDepartments)
            .FirstOrDefaultAsync(
                x => x.Id == PositionId || (x.CompanyId == companyId && x.Code == "ADMIN"),
                cancellationToken);

        if (position is null)
        {
            position = new Position
            {
                Id = PositionId,
                CompanyId = companyId,
                Code = "ADMIN",
                Name = "Administrator",
                IsActive = true,
                SortOrder = 1,
                CreatedAt = utcNow
            };
            db.Positions.Add(position);
            await db.SaveChangesAsync(cancellationToken);
        }

        // Branch-level assignment (no department) requires PositionBranches mapping.
        if (!position.PositionBranches.Any(x => x.BranchId == branchId))
        {
            db.PositionBranches.Add(new PositionBranch
            {
                PositionId = position.Id,
                BranchId = branchId
            });
        }

        // Drop legacy department-only mapping for the seed IT department.
        var legacyDeptMappings = position.PositionDepartments
            .Where(x => x.DepartmentId == LegacySeedDepartmentId)
            .ToList();
        foreach (var mapping in legacyDeptMappings)
        {
            db.PositionDepartments.Remove(mapping);
        }

        await db.SaveChangesAsync(cancellationToken);
        return position;
    }

    private static async Task TryRemoveLegacySeedOrgAsync(
        DmsDbContext db,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var usersStillOnLegacyBranch = await db.Users
            .AnyAsync(x => x.BranchId == LegacySeedBranchId, cancellationToken);

        if (usersStillOnLegacyBranch)
        {
            return;
        }

        var legacyDept = await db.Departments
            .FirstOrDefaultAsync(x => x.Id == LegacySeedDepartmentId, cancellationToken);

        if (legacyDept is not null)
        {
            var deptInUse = await db.Users.AnyAsync(
                x => x.DepartmentId == LegacySeedDepartmentId,
                cancellationToken);
            var positionDeptInUse = await db.PositionDepartments.AnyAsync(
                x => x.DepartmentId == LegacySeedDepartmentId,
                cancellationToken);

            if (!deptInUse && !positionDeptInUse)
            {
                db.Departments.Remove(legacyDept);
                await db.SaveChangesAsync(cancellationToken);
                logger.LogInformation("Removed legacy seed department IT (Head Office).");
            }
        }

        var legacyBranch = await db.Branches
            .FirstOrDefaultAsync(x => x.Id == LegacySeedBranchId, cancellationToken);

        if (legacyBranch is not null)
        {
            var hasDepartments = await db.Departments.AnyAsync(
                x => x.BranchId == LegacySeedBranchId,
                cancellationToken);
            var hasUsers = await db.Users.AnyAsync(
                x => x.BranchId == LegacySeedBranchId,
                cancellationToken);
            var hasPositionBranches = await db.PositionBranches.AnyAsync(
                x => x.BranchId == LegacySeedBranchId,
                cancellationToken);

            if (!hasDepartments && !hasUsers && !hasPositionBranches)
            {
                db.Branches.Remove(legacyBranch);
                await db.SaveChangesAsync(cancellationToken);
                logger.LogInformation("Removed legacy seed branch Head Office (HQ).");
            }
        }
    }

    /// <summary>
    /// Company admins manage org/users/roles inside their company.
    /// Shared platform catalogs (Function Groups, Menus, Company create/delete) stay system-admin only.
    /// </summary>
    private static readonly string[] ExcludedPermissionCodes =
    [
        PermissionCodes.FunctionGroupView,
        PermissionCodes.FunctionGroupAdd,
        PermissionCodes.FunctionGroupEdit,
        PermissionCodes.FunctionGroupDelete,
        PermissionCodes.FunctionGroupExport,
        PermissionCodes.MenuView,
        PermissionCodes.MenuAdd,
        PermissionCodes.MenuEdit,
        PermissionCodes.MenuDelete,
        PermissionCodes.MenuExport,
        PermissionCodes.CompanyAdd,
        PermissionCodes.CompanyDelete,
    ];

    private static async Task SyncCompanyAdminRolePermissionsAsync(
        DmsDbContext db,
        Guid companyId,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken)
    {
        var roleId = await db.Roles
            .Where(x => x.Id == AdminRoleId || (x.CompanyId == companyId && x.Code == "ADMIN_EMS"))
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (roleId == Guid.Empty)
        {
            return;
        }

        var allowedPermissions = await db.Permissions
            .AsNoTracking()
            .Where(x => x.IsActive && !ExcludedPermissionCodes.Contains(x.Code))
            .Select(x => new { x.Id, x.Code })
            .ToListAsync(cancellationToken);

        var allowedIds = allowedPermissions.Select(x => x.Id).ToHashSet();

        var existing = await db.RolePermissions
            .Where(x => x.RoleId == roleId)
            .Include(x => x.Permission)
            .ToListAsync(cancellationToken);

        foreach (var row in existing.Where(x => !allowedIds.Contains(x.PermissionId)).ToList())
        {
            db.RolePermissions.Remove(row);
        }

        var existingIds = existing.Select(x => x.PermissionId).ToHashSet();
        foreach (var permission in allowedPermissions.Where(x => !existingIds.Contains(x.Id)))
        {
            db.RolePermissions.Add(new RolePermission
            {
                Id = Guid.NewGuid(),
                RoleId = roleId,
                PermissionId = permission.Id,
                DataScope = DataScope.Company,
                CreatedAt = utcNow
            });
        }
    }
}
