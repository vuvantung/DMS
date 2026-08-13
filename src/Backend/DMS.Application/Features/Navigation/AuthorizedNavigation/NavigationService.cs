using DMS.Application.Abstractions;
using DMS.Application.Features.Authorization.PermissionEvaluation;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Navigation.AuthorizedNavigation;

public sealed class NavigationService : INavigationService
{
    private readonly IDmsDbContext _dbContext;
    private readonly IPermissionEvaluator _permissionEvaluator;

    public NavigationService(IDmsDbContext dbContext, IPermissionEvaluator permissionEvaluator)
    {
        _dbContext = dbContext;
        _permissionEvaluator = permissionEvaluator;
    }

    public async Task<Result<IReadOnlyList<NavigationGroupDto>>> GetAuthorizedNavigationAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var userExists = await _dbContext.Users
            .AnyAsync(x => x.Id == userId, cancellationToken);

        if (!userExists)
        {
            return Result.NotFound<IReadOnlyList<NavigationGroupDto>>("User was not found.");
        }

        var permissionsResult = await _permissionEvaluator.GetEffectivePermissionsAsync(
            userId,
            cancellationToken);

        if (permissionsResult.IsFailure)
        {
            return Result.Failure<IReadOnlyList<NavigationGroupDto>>(
                permissionsResult.Error!,
                permissionsResult.ErrorType);
        }

        var permissionCodes = permissionsResult.Value
            .Select(x => x.PermissionCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var groups = await _dbContext.FunctionGroups
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        var menus = await _dbContext.Menus
            .AsNoTracking()
            .Include(x => x.MenuPermissions)
                .ThenInclude(x => x.Permission)
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        var visibleMenus = menus
            .Where(menu => IsMenuAuthorized(menu, permissionCodes))
            .ToList();

        var visibleById = visibleMenus.ToDictionary(x => x.Id);
        var childrenByParentId = menus
            .Where(x => x.ParentMenuId.HasValue)
            .GroupBy(x => x.ParentMenuId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<NavigationGroupDto>();

        foreach (var group in groups)
        {
            var groupMenus = menus
                .Where(x => x.FunctionGroupId == group.Id && x.ParentMenuId is null)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Code)
                .ToList();

            var rootDtos = new List<NavigationMenuDto>();

            foreach (var root in groupMenus)
            {
                var tree = BuildVisibleTree(root, visibleById, childrenByParentId);
                if (tree is not null)
                {
                    rootDtos.Add(tree);
                }
            }

            if (rootDtos.Count == 0)
            {
                continue;
            }

            result.Add(new NavigationGroupDto
            {
                Id = group.Id,
                Code = group.Code,
                Name = group.Name,
                SortOrder = group.SortOrder,
                Menus = rootDtos
            });
        }

        return Result.Success<IReadOnlyList<NavigationGroupDto>>(result);
    }

    private static bool IsMenuAuthorized(Menu menu, HashSet<string> permissionCodes)
    {
        // Menus with no MenuPermissions (including Home) are always visible.
        if (menu.MenuPermissions.Count == 0)
        {
            return true;
        }

        // OR: user needs any one of the linked permission codes.
        return menu.MenuPermissions.Any(mp =>
            permissionCodes.Contains(mp.Permission.Code));
    }

    /// <summary>
    /// Includes a node if it is itself visible or has any visible descendant.
    /// </summary>
    private static NavigationMenuDto? BuildVisibleTree(
        Menu menu,
        IReadOnlyDictionary<Guid, Menu> visibleById,
        IReadOnlyDictionary<Guid, List<Menu>> childrenByParentId)
    {
        var childMenus = childrenByParentId.TryGetValue(menu.Id, out var children)
            ? children.OrderBy(x => x.SortOrder).ThenBy(x => x.Code).ToList()
            : [];

        var childDtos = new List<NavigationMenuDto>();
        foreach (var child in childMenus)
        {
            var childDto = BuildVisibleTree(child, visibleById, childrenByParentId);
            if (childDto is not null)
            {
                childDtos.Add(childDto);
            }
        }

        var isSelfVisible = visibleById.ContainsKey(menu.Id);
        if (!isSelfVisible && childDtos.Count == 0)
        {
            return null;
        }

        return new NavigationMenuDto
        {
            Id = menu.Id,
            Code = menu.Code,
            Name = menu.Name,
            Path = menu.Path,
            Icon = menu.Icon,
            SortOrder = menu.SortOrder,
            Children = childDtos
        };
    }
}
