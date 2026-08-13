using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Navigation.Menus;

public interface IMenuService
{
    Task<Result<IReadOnlyList<MenuDto>>> GetAllAsync(Guid? functionGroupId, CancellationToken cancellationToken);

    Task<Result<MenuDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<MenuDto>> CreateAsync(CreateMenuRequest request, CancellationToken cancellationToken);

    Task<Result<MenuDto>> UpdateAsync(Guid id, UpdateMenuRequest request, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class MenuService : IMenuService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public MenuService(IDmsDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<Result<IReadOnlyList<MenuDto>>> GetAllAsync(
        Guid? functionGroupId,
        CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<IReadOnlyList<MenuDto>>(access.Error!, access.ErrorType);
        }

        var query = _dbContext.Menus
            .AsNoTracking()
            .Include(x => x.FunctionGroup)
            .AsQueryable();

        if (functionGroupId.HasValue)
        {
            query = query.Where(x => x.FunctionGroupId == functionGroupId.Value);
        }

        var menus = await query
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<MenuDto>>(
            menus.Select(x => MapToDto(x, includePermissions: false)).ToList());
    }

    public async Task<Result<MenuDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<MenuDto>(access.Error!, access.ErrorType);
        }

        var menu = await _dbContext.Menus
            .AsNoTracking()
            .Include(x => x.FunctionGroup)
            .Include(x => x.MenuPermissions)
                .ThenInclude(x => x.Permission)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (menu is null)
        {
            return Result.NotFound<MenuDto>("Menu was not found.");
        }

        return Result.Success(MapToDto(menu, includePermissions: true));
    }

    public async Task<Result<MenuDto>> CreateAsync(
        CreateMenuRequest request,
        CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<MenuDto>(access.Error!, access.ErrorType);
        }

        var functionGroup = await _dbContext.FunctionGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.FunctionGroupId, cancellationToken);

        if (functionGroup is null)
        {
            return Result.Failure<MenuDto>("Function group was not found.", ErrorType.Validation);
        }

        var parentValidation = await ValidateParentMenuAsync(
            request.ParentMenuId,
            request.FunctionGroupId,
            excludeMenuId: null,
            cancellationToken);

        if (parentValidation is not null)
        {
            return Result.Failure<MenuDto>(parentValidation, ErrorType.Validation);
        }

        var codeExists = await _dbContext.Menus
            .AnyAsync(x => x.Code == request.Code, cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<MenuDto>("A menu with the same code already exists.");
        }

        var menu = new Menu
        {
            FunctionGroupId = request.FunctionGroupId,
            ParentMenuId = request.ParentMenuId,
            Code = request.Code,
            Name = request.Name,
            Path = request.Path,
            Icon = request.Icon,
            SortOrder = request.SortOrder,
            IsActive = request.IsActive
        };

        AuditHelper.SetCreated(menu, DateTimeOffset.UtcNow);

        _dbContext.Menus.Add(menu);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new MenuDto
        {
            Id = menu.Id,
            FunctionGroupId = menu.FunctionGroupId,
            FunctionGroupName = functionGroup.Name,
            ParentMenuId = menu.ParentMenuId,
            Code = menu.Code,
            Name = menu.Name,
            Path = menu.Path,
            Icon = menu.Icon,
            SortOrder = menu.SortOrder,
            IsActive = menu.IsActive,
            CreatedAt = menu.CreatedAt,
            UpdatedAt = menu.UpdatedAt
        });
    }

    public async Task<Result<MenuDto>> UpdateAsync(
        Guid id,
        UpdateMenuRequest request,
        CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<MenuDto>(access.Error!, access.ErrorType);
        }

        var menu = await _dbContext.Menus
            .Include(x => x.FunctionGroup)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (menu is null)
        {
            return Result.NotFound<MenuDto>("Menu was not found.");
        }

        // FunctionGroupId is immutable on update.
        var parentValidation = await ValidateParentMenuAsync(
            request.ParentMenuId,
            menu.FunctionGroupId,
            excludeMenuId: id,
            cancellationToken);

        if (parentValidation is not null)
        {
            return Result.Failure<MenuDto>(parentValidation, ErrorType.Validation);
        }

        if (request.ParentMenuId == id)
        {
            return Result.Failure<MenuDto>("A menu cannot be its own parent.", ErrorType.Validation);
        }

        var codeExists = await _dbContext.Menus
            .AnyAsync(x => x.Code == request.Code && x.Id != id, cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<MenuDto>("A menu with the same code already exists.");
        }

        menu.ParentMenuId = request.ParentMenuId;
        menu.Code = request.Code;
        menu.Name = request.Name;
        menu.Path = request.Path;
        menu.Icon = request.Icon;
        menu.SortOrder = request.SortOrder;
        menu.IsActive = request.IsActive;

        AuditHelper.SetUpdated(menu, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(menu, includePermissions: false));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return access;
        }

        var menu = await _dbContext.Menus
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (menu is null)
        {
            return Result.NotFound("Menu was not found.");
        }

        var hasChildren = await _dbContext.Menus
            .AnyAsync(x => x.ParentMenuId == id, cancellationToken);

        if (hasChildren)
        {
            return Result.Conflict("Cannot delete menu while child menus exist.");
        }

        var hasMenuPermissions = await _dbContext.MenuPermissions
            .AnyAsync(x => x.MenuId == id, cancellationToken);

        if (hasMenuPermissions)
        {
            return Result.Conflict("Cannot delete menu while menu permissions exist.");
        }

        _dbContext.Menus.Remove(menu);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task<string?> ValidateParentMenuAsync(
        Guid? parentMenuId,
        Guid functionGroupId,
        Guid? excludeMenuId,
        CancellationToken cancellationToken)
    {
        if (!parentMenuId.HasValue)
        {
            return null;
        }

        var parent = await _dbContext.Menus
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == parentMenuId.Value, cancellationToken);

        if (parent is null)
        {
            return "Parent menu was not found.";
        }

        if (parent.FunctionGroupId != functionGroupId)
        {
            return "Parent menu must belong to the same function group.";
        }

        if (excludeMenuId.HasValue && parent.Id == excludeMenuId.Value)
        {
            return "A menu cannot be its own parent.";
        }

        return null;
    }

    private static MenuDto MapToDto(Menu menu, bool includePermissions) => new()
    {
        Id = menu.Id,
        FunctionGroupId = menu.FunctionGroupId,
        FunctionGroupName = menu.FunctionGroup?.Name ?? string.Empty,
        ParentMenuId = menu.ParentMenuId,
        Code = menu.Code,
        Name = menu.Name,
        Path = menu.Path,
        Icon = menu.Icon,
        SortOrder = menu.SortOrder,
        IsActive = menu.IsActive,
        PermissionIds = includePermissions
            ? menu.MenuPermissions.Select(x => x.PermissionId).ToList()
            : null,
        PermissionCodes = includePermissions
            ? menu.MenuPermissions.Select(x => x.Permission.Code).ToList()
            : null,
        CreatedAt = menu.CreatedAt,
        UpdatedAt = menu.UpdatedAt
    };
}
