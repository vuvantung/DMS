using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Navigation.MenuPermissions;

public interface IMenuPermissionService
{
    Task<Result<IReadOnlyList<MenuPermissionDto>>> GetByMenuIdAsync(
        Guid menuId,
        CancellationToken cancellationToken);

    Task<Result<MenuPermissionDto>> AssignAsync(
        Guid menuId,
        AssignMenuPermissionRequest request,
        CancellationToken cancellationToken);

    Task<Result> RemoveAsync(Guid menuPermissionId, CancellationToken cancellationToken);
}

public sealed class MenuPermissionService : IMenuPermissionService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public MenuPermissionService(IDmsDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<Result<IReadOnlyList<MenuPermissionDto>>> GetByMenuIdAsync(
        Guid menuId,
        CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<IReadOnlyList<MenuPermissionDto>>(access.Error!, access.ErrorType);
        }

        var menuExists = await _dbContext.Menus
            .AnyAsync(x => x.Id == menuId, cancellationToken);

        if (!menuExists)
        {
            return Result.NotFound<IReadOnlyList<MenuPermissionDto>>("Menu was not found.");
        }

        var menuPermissions = await _dbContext.MenuPermissions
            .AsNoTracking()
            .Include(x => x.Permission)
            .Where(x => x.MenuId == menuId)
            .OrderBy(x => x.Permission.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<MenuPermissionDto>>(
            menuPermissions.Select(MapToDto).ToList());
    }

    public async Task<Result<MenuPermissionDto>> AssignAsync(
        Guid menuId,
        AssignMenuPermissionRequest request,
        CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<MenuPermissionDto>(access.Error!, access.ErrorType);
        }
        var menuExists = await _dbContext.Menus
            .AnyAsync(x => x.Id == menuId, cancellationToken);

        if (!menuExists)
        {
            return Result.NotFound<MenuPermissionDto>("Menu was not found.");
        }

        var permission = await _dbContext.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.PermissionId, cancellationToken);

        if (permission is null)
        {
            return Result.Failure<MenuPermissionDto>("Permission was not found.", ErrorType.Validation);
        }

        if (!permission.IsActive)
        {
            return Result.Failure<MenuPermissionDto>("Permission is not active.", ErrorType.Validation);
        }

        var duplicate = await _dbContext.MenuPermissions
            .AnyAsync(
                x => x.MenuId == menuId && x.PermissionId == request.PermissionId,
                cancellationToken);

        if (duplicate)
        {
            return Result.Conflict<MenuPermissionDto>("This permission is already assigned to the menu.");
        }

        var menuPermission = new MenuPermission
        {
            MenuId = menuId,
            PermissionId = request.PermissionId
        };

        AuditHelper.SetCreated(menuPermission, DateTimeOffset.UtcNow);

        _dbContext.MenuPermissions.Add(menuPermission);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new MenuPermissionDto
        {
            Id = menuPermission.Id,
            MenuId = menuPermission.MenuId,
            PermissionId = menuPermission.PermissionId,
            PermissionCode = permission.Code,
            PermissionName = permission.Name,
            CreatedAt = menuPermission.CreatedAt,
            UpdatedAt = menuPermission.UpdatedAt
        });
    }

    public async Task<Result> RemoveAsync(Guid menuPermissionId, CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return access;
        }

        var menuPermission = await _dbContext.MenuPermissions
            .FirstOrDefaultAsync(x => x.Id == menuPermissionId, cancellationToken);

        if (menuPermission is null)
        {
            return Result.NotFound("Menu permission was not found.");
        }

        _dbContext.MenuPermissions.Remove(menuPermission);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static MenuPermissionDto MapToDto(MenuPermission menuPermission) => new()
    {
        Id = menuPermission.Id,
        MenuId = menuPermission.MenuId,
        PermissionId = menuPermission.PermissionId,
        PermissionCode = menuPermission.Permission.Code,
        PermissionName = menuPermission.Permission.Name,
        CreatedAt = menuPermission.CreatedAt,
        UpdatedAt = menuPermission.UpdatedAt
    };
}
