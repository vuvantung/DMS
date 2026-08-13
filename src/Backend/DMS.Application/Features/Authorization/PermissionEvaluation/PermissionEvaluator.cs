using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Constants;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Authorization.PermissionEvaluation;

public sealed class PermissionEvaluator : IPermissionEvaluator
{
    private readonly IDmsDbContext _dbContext;

    public PermissionEvaluator(IDmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<IReadOnlyList<EffectivePermissionDto>>> GetEffectivePermissionsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var userExists = await _dbContext.Users
            .AnyAsync(x => x.Id == userId, cancellationToken);

        if (!userExists)
        {
            return Result.NotFound<IReadOnlyList<EffectivePermissionDto>>("User was not found.");
        }

        var grants = await _dbContext.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .SelectMany(x => x.Role.RolePermissions)
            .Where(x => x.Permission.IsActive)
            .Select(x => new { x.Permission.Code, x.DataScope })
            .ToListAsync(cancellationToken);

        var effective = new Dictionary<string, DataScope>(StringComparer.OrdinalIgnoreCase);

        foreach (var grant in grants)
        {
            if (!effective.TryGetValue(grant.Code, out var existingScope) ||
                DataScopeRules.IsWider(grant.DataScope, existingScope))
            {
                effective[grant.Code] = grant.DataScope;
            }
        }

        var result = effective
            .OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
            .Select(x => new EffectivePermissionDto
            {
                PermissionCode = x.Key,
                DataScope = x.Value
            })
            .ToList();

        return Result.Success<IReadOnlyList<EffectivePermissionDto>>(result);
    }

    public async Task<Result<bool>> HasPermissionAsync(
        Guid userId,
        string permissionCode,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(permissionCode))
        {
            return Result.Failure<bool>("Permission code is required.", ErrorType.Validation);
        }

        var effectiveResult = await GetEffectivePermissionsAsync(userId, cancellationToken);

        if (effectiveResult.IsFailure)
        {
            return Result.Failure<bool>(effectiveResult.Error!, effectiveResult.ErrorType);
        }

        var hasPermission = effectiveResult.Value.Any(
            x => string.Equals(x.PermissionCode, permissionCode, StringComparison.OrdinalIgnoreCase));

        return Result.Success(hasPermission);
    }
}
