using DMS.Application.Abstractions;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Authorization.Permissions;

public interface IPermissionService
{
    Task<Result<IReadOnlyList<PermissionDto>>> GetAllAsync(string? module, CancellationToken cancellationToken);

    Task<Result<PermissionDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class PermissionService : IPermissionService
{
    private readonly IDmsDbContext _dbContext;

    public PermissionService(IDmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<IReadOnlyList<PermissionDto>>> GetAllAsync(
        string? module,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Permissions
            .AsNoTracking()
            .Include(x => x.Action)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(module))
        {
            query = query.Where(x => x.Module == module);
        }

        var permissions = await query
            .OrderBy(x => x.Module)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<PermissionDto>>(permissions.Select(MapToDto).ToList());
    }

    public async Task<Result<PermissionDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var permission = await _dbContext.Permissions
            .AsNoTracking()
            .Include(x => x.Action)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (permission is null)
        {
            return Result.NotFound<PermissionDto>("Permission was not found.");
        }

        return Result.Success(MapToDto(permission));
    }

    private static PermissionDto MapToDto(Permission permission) => new()
    {
        Id = permission.Id,
        Code = permission.Code,
        Name = permission.Name,
        Module = permission.Module,
        ActionId = permission.ActionId,
        ActionCode = permission.Action.Code,
        ActionName = permission.Action.Name,
        Description = permission.Description,
        IsActive = permission.IsActive,
        CreatedAt = permission.CreatedAt,
        UpdatedAt = permission.UpdatedAt
    };
}
