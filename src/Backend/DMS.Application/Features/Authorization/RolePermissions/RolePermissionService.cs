using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Constants;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Authorization.RolePermissions;

public interface IRolePermissionService
{
    Task<Result<IReadOnlyList<RolePermissionDto>>> GetByRoleIdAsync(
        Guid roleId,
        CancellationToken cancellationToken);

    Task<Result<RolePermissionDto>> AssignAsync(
        Guid roleId,
        AssignRolePermissionRequest request,
        CancellationToken cancellationToken);

    Task<Result<RolePermissionDto>> UpdateScopeAsync(
        Guid rolePermissionId,
        UpdateRolePermissionScopeRequest request,
        CancellationToken cancellationToken);

    Task<Result> RemoveAsync(Guid rolePermissionId, CancellationToken cancellationToken);
}

public sealed class RolePermissionService : IRolePermissionService
{
    private readonly IDmsDbContext _dbContext;

    public RolePermissionService(IDmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<IReadOnlyList<RolePermissionDto>>> GetByRoleIdAsync(
        Guid roleId,
        CancellationToken cancellationToken)
    {
        var roleExists = await _dbContext.Roles
            .AnyAsync(x => x.Id == roleId, cancellationToken);

        if (!roleExists)
        {
            return Result.NotFound<IReadOnlyList<RolePermissionDto>>("Role was not found.");
        }

        var rolePermissions = await _dbContext.RolePermissions
            .AsNoTracking()
            .Include(x => x.Permission)
            .Where(x => x.RoleId == roleId)
            .OrderBy(x => x.Permission.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<RolePermissionDto>>(
            rolePermissions.Select(MapToDto).ToList());
    }

    public async Task<Result<RolePermissionDto>> AssignAsync(
        Guid roleId,
        AssignRolePermissionRequest request,
        CancellationToken cancellationToken)
    {
        var roleExists = await _dbContext.Roles
            .AnyAsync(x => x.Id == roleId, cancellationToken);

        if (!roleExists)
        {
            return Result.NotFound<RolePermissionDto>("Role was not found.");
        }

        if (!Enum.IsDefined(typeof(DataScope), request.DataScope))
        {
            return Result.Failure<RolePermissionDto>("DataScope is not valid.", ErrorType.Validation);
        }

        // DataScope.Custom is allowed and stored, but custom filter rules are not implemented yet.
        var permission = await _dbContext.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PermissionId, cancellationToken);

        if (permission is null)
        {
            return Result.Failure<RolePermissionDto>("Permission was not found.", ErrorType.Validation);
        }

        if (!permission.IsActive)
        {
            return Result.Failure<RolePermissionDto>("Permission is not active.", ErrorType.Validation);
        }

        var duplicate = await _dbContext.RolePermissions
            .AnyAsync(
                x => x.RoleId == roleId && x.PermissionId == request.PermissionId,
                cancellationToken);

        if (duplicate)
        {
            return Result.Conflict<RolePermissionDto>("This permission is already assigned to the role.");
        }

        var rolePermission = new RolePermission
        {
            RoleId = roleId,
            PermissionId = request.PermissionId,
            DataScope = request.DataScope
        };

        AuditHelper.SetCreated(rolePermission, DateTimeOffset.UtcNow);

        _dbContext.RolePermissions.Add(rolePermission);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new RolePermissionDto
        {
            Id = rolePermission.Id,
            RoleId = rolePermission.RoleId,
            PermissionId = rolePermission.PermissionId,
            PermissionCode = permission.Code,
            PermissionName = permission.Name,
            DataScope = rolePermission.DataScope,
            CreatedAt = rolePermission.CreatedAt,
            UpdatedAt = rolePermission.UpdatedAt
        });
    }

    public async Task<Result<RolePermissionDto>> UpdateScopeAsync(
        Guid rolePermissionId,
        UpdateRolePermissionScopeRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(DataScope), request.DataScope))
        {
            return Result.Failure<RolePermissionDto>("DataScope is not valid.", ErrorType.Validation);
        }

        // DataScope.Custom is allowed and stored, but custom filter rules are not implemented yet.
        var rolePermission = await _dbContext.RolePermissions
            .Include(x => x.Permission)
            .FirstOrDefaultAsync(x => x.Id == rolePermissionId, cancellationToken);

        if (rolePermission is null)
        {
            return Result.NotFound<RolePermissionDto>("Role permission was not found.");
        }

        rolePermission.DataScope = request.DataScope;

        AuditHelper.SetUpdated(rolePermission, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(rolePermission));
    }

    public async Task<Result> RemoveAsync(Guid rolePermissionId, CancellationToken cancellationToken)
    {
        var rolePermission = await _dbContext.RolePermissions
            .FirstOrDefaultAsync(x => x.Id == rolePermissionId, cancellationToken);

        if (rolePermission is null)
        {
            return Result.NotFound("Role permission was not found.");
        }

        _dbContext.RolePermissions.Remove(rolePermission);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static RolePermissionDto MapToDto(RolePermission rolePermission) => new()
    {
        Id = rolePermission.Id,
        RoleId = rolePermission.RoleId,
        PermissionId = rolePermission.PermissionId,
        PermissionCode = rolePermission.Permission.Code,
        PermissionName = rolePermission.Permission.Name,
        DataScope = rolePermission.DataScope,
        CreatedAt = rolePermission.CreatedAt,
        UpdatedAt = rolePermission.UpdatedAt
    };
}
