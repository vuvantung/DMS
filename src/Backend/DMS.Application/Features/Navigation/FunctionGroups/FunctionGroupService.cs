using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Navigation.FunctionGroups;

public interface IFunctionGroupService
{
    Task<Result<IReadOnlyList<FunctionGroupDto>>> GetAllAsync(CancellationToken cancellationToken);

    Task<Result<FunctionGroupDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<FunctionGroupDto>> CreateAsync(
        CreateFunctionGroupRequest request,
        CancellationToken cancellationToken);

    Task<Result<FunctionGroupDto>> UpdateAsync(
        Guid id,
        UpdateFunctionGroupRequest request,
        CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class FunctionGroupService : IFunctionGroupService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICurrentUser _currentUser;

    public FunctionGroupService(IDmsDbContext dbContext, ICurrentUser currentUser)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
    }

    public async Task<Result<IReadOnlyList<FunctionGroupDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<IReadOnlyList<FunctionGroupDto>>(access.Error!, access.ErrorType);
        }

        var groups = await _dbContext.FunctionGroups
            .AsNoTracking()
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<FunctionGroupDto>>(groups.Select(MapToDto).ToList());
    }

    public async Task<Result<FunctionGroupDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<FunctionGroupDto>(access.Error!, access.ErrorType);
        }

        var group = await _dbContext.FunctionGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (group is null)
        {
            return Result.NotFound<FunctionGroupDto>("Function group was not found.");
        }

        return Result.Success(MapToDto(group));
    }

    public async Task<Result<FunctionGroupDto>> CreateAsync(
        CreateFunctionGroupRequest request,
        CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<FunctionGroupDto>(access.Error!, access.ErrorType);
        }

        var codeExists = await _dbContext.FunctionGroups
            .AnyAsync(x => x.Code == request.Code, cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<FunctionGroupDto>("A function group with the same code already exists.");
        }

        var group = new FunctionGroup
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            SortOrder = request.SortOrder,
            IsActive = request.IsActive
        };

        AuditHelper.SetCreated(group, DateTimeOffset.UtcNow);

        _dbContext.FunctionGroups.Add(group);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(group));
    }

    public async Task<Result<FunctionGroupDto>> UpdateAsync(
        Guid id,
        UpdateFunctionGroupRequest request,
        CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return Result.Failure<FunctionGroupDto>(access.Error!, access.ErrorType);
        }

        var group = await _dbContext.FunctionGroups
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (group is null)
        {
            return Result.NotFound<FunctionGroupDto>("Function group was not found.");
        }

        var codeExists = await _dbContext.FunctionGroups
            .AnyAsync(x => x.Code == request.Code && x.Id != id, cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<FunctionGroupDto>("A function group with the same code already exists.");
        }

        group.Code = request.Code;
        group.Name = request.Name;
        group.Description = request.Description;
        group.SortOrder = request.SortOrder;
        group.IsActive = request.IsActive;

        AuditHelper.SetUpdated(group, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(group));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var access = SystemCatalogAccess.EnsureSystemAdmin(_currentUser);
        if (access.IsFailure)
        {
            return access;
        }

        var group = await _dbContext.FunctionGroups
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (group is null)
        {
            return Result.NotFound("Function group was not found.");
        }

        var hasMenus = await _dbContext.Menus
            .AnyAsync(x => x.FunctionGroupId == id, cancellationToken);

        if (hasMenus)
        {
            return Result.Conflict("Cannot delete function group while menus exist.");
        }

        _dbContext.FunctionGroups.Remove(group);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static FunctionGroupDto MapToDto(FunctionGroup group) => new()
    {
        Id = group.Id,
        Code = group.Code,
        Name = group.Name,
        Description = group.Description,
        SortOrder = group.SortOrder,
        IsActive = group.IsActive,
        CreatedAt = group.CreatedAt,
        UpdatedAt = group.UpdatedAt
    };
}
