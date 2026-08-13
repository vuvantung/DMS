using DMS.Application.Abstractions;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Authorization.Actions;

public interface IActionService
{
    Task<Result<IReadOnlyList<ActionDto>>> GetAllAsync(CancellationToken cancellationToken);

    Task<Result<ActionDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class ActionService : IActionService
{
    private readonly IDmsDbContext _dbContext;

    public ActionService(IDmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<IReadOnlyList<ActionDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var actions = await _dbContext.Actions
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<ActionDto>>(actions.Select(MapToDto).ToList());
    }

    public async Task<Result<ActionDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var action = await _dbContext.Actions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (action is null)
        {
            return Result.NotFound<ActionDto>("Action was not found.");
        }

        return Result.Success(MapToDto(action));
    }

    private static ActionDto MapToDto(ActionDefinition action) => new()
    {
        Id = action.Id,
        Code = action.Code,
        Name = action.Name,
        Description = action.Description,
        SortOrder = action.SortOrder,
        IsActive = action.IsActive,
        CreatedAt = action.CreatedAt,
        UpdatedAt = action.UpdatedAt
    };
}
