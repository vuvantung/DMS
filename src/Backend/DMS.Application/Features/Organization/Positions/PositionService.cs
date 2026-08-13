using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Organization.Positions;

public interface IPositionService
{
    Task<Result<IReadOnlyList<PositionDto>>> GetAllAsync(
        Guid? companyId,
        Guid? branchId,
        Guid? departmentId,
        bool forAssignment,
        CancellationToken cancellationToken);

    Task<Result<PositionDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<PositionDto>> CreateAsync(CreatePositionRequest request, CancellationToken cancellationToken);

    Task<Result<PositionDto>> UpdateAsync(
        Guid id,
        UpdatePositionRequest request,
        CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class PositionService : IPositionService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICompanyAccessScope _companyAccessScope;

    public PositionService(IDmsDbContext dbContext, ICompanyAccessScope companyAccessScope)
    {
        _dbContext = dbContext;
        _companyAccessScope = companyAccessScope;
    }

    public async Task<Result<IReadOnlyList<PositionDto>>> GetAllAsync(
        Guid? companyId,
        Guid? branchId,
        Guid? departmentId,
        bool forAssignment,
        CancellationToken cancellationToken)
    {
        var filter = await CompanyAccessFilter.ResolveListCompanyFilterAsync(
            _companyAccessScope,
            companyId,
            cancellationToken);
        if (filter.IsFailure)
        {
            return Result.Failure<IReadOnlyList<PositionDto>>(filter.Error!, filter.ErrorType);
        }

        var query = _dbContext.Positions
            .AsNoTracking()
            .Include(x => x.PositionBranches)
            .Include(x => x.PositionDepartments)
            .AsQueryable();

        if (filter.Value.HasValue)
        {
            query = query.Where(x => x.CompanyId == filter.Value.Value);
        }

        if (forAssignment)
        {
            if (!branchId.HasValue)
            {
                return Result.Success<IReadOnlyList<PositionDto>>(Array.Empty<PositionDto>());
            }

            if (departmentId.HasValue)
            {
                query = query.Where(x =>
                    x.IsActive &&
                    x.PositionDepartments.Any(d => d.DepartmentId == departmentId.Value));
            }
            else
            {
                query = query.Where(x =>
                    x.IsActive &&
                    x.PositionBranches.Any(b => b.BranchId == branchId.Value));
            }
        }

        var positions = await query
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<PositionDto>>(positions.Select(MapToDto).ToList());
    }

    public async Task<Result<PositionDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var position = await _dbContext.Positions
            .AsNoTracking()
            .Include(x => x.PositionBranches)
            .Include(x => x.PositionDepartments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (position is null)
        {
            return Result.NotFound<PositionDto>("Position was not found.");
        }

        return Result.Success(MapToDto(position));
    }

    public async Task<Result<PositionDto>> CreateAsync(
        CreatePositionRequest request,
        CancellationToken cancellationToken)
    {
        var access = await _companyAccessScope.EnsureCompanyAccessAsync(request.CompanyId, cancellationToken);
        if (access.IsFailure)
        {
            return Result.Failure<PositionDto>(access.Error!, access.ErrorType);
        }

        var mappingResult = await ResolveMappingsAsync(
            request.CompanyId,
            request.BranchIds,
            request.DepartmentIds,
            cancellationToken);

        if (mappingResult.IsFailure)
        {
            return Result.Failure<PositionDto>(mappingResult.Error!, mappingResult.ErrorType);
        }

        var (branchIds, departmentIds) = mappingResult.Value;

        var codeExists = await _dbContext.Positions
            .AnyAsync(x => x.CompanyId == request.CompanyId && x.Code == request.Code, cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<PositionDto>(
                "A position with the same code already exists in this company.");
        }

        var maxOrder = await _dbContext.Positions
            .Where(x => x.CompanyId == request.CompanyId)
            .Select(x => (int?)x.SortOrder)
            .MaxAsync(cancellationToken);

        var position = new Position
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive,
            SortOrder = (maxOrder ?? 0) + 1
        };

        ApplyMappings(position, branchIds, departmentIds);
        AuditHelper.SetCreated(position, DateTimeOffset.UtcNow);

        _dbContext.Positions.Add(position);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(position));
    }

    public async Task<Result<PositionDto>> UpdateAsync(
        Guid id,
        UpdatePositionRequest request,
        CancellationToken cancellationToken)
    {
        var position = await _dbContext.Positions
            .Include(x => x.PositionBranches)
            .Include(x => x.PositionDepartments)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (position is null)
        {
            return Result.NotFound<PositionDto>("Position was not found.");
        }

        var mappingResult = await ResolveMappingsAsync(
            request.CompanyId,
            request.BranchIds,
            request.DepartmentIds,
            cancellationToken);

        if (mappingResult.IsFailure)
        {
            return Result.Failure<PositionDto>(mappingResult.Error!, mappingResult.ErrorType);
        }

        var (branchIds, departmentIds) = mappingResult.Value;

        var codeExists = await _dbContext.Positions
            .AnyAsync(
                x => x.CompanyId == request.CompanyId && x.Code == request.Code && x.Id != id,
                cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<PositionDto>(
                "A position with the same code already exists in this company.");
        }

        position.CompanyId = request.CompanyId;
        position.Code = request.Code;
        position.Name = request.Name;
        position.Description = request.Description;
        position.IsActive = request.IsActive;
        position.SortOrder = request.SortOrder;

        position.PositionBranches.Clear();
        position.PositionDepartments.Clear();
        ApplyMappings(position, branchIds, departmentIds);

        AuditHelper.SetUpdated(position, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(position));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var position = await _dbContext.Positions
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (position is null)
        {
            return Result.NotFound("Position was not found.");
        }

        var hasUsers = await _dbContext.Users
            .AnyAsync(x => x.PositionId == id, cancellationToken);

        if (hasUsers)
        {
            return Result.Conflict("Cannot delete position while users exist.");
        }

        _dbContext.Positions.Remove(position);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task<Result<(IReadOnlyList<Guid> BranchIds, IReadOnlyList<Guid> DepartmentIds)>> ResolveMappingsAsync(
        Guid companyId,
        IReadOnlyList<Guid> branchIds,
        IReadOnlyList<Guid> departmentIds,
        CancellationToken cancellationToken)
    {
        var companyExists = await _dbContext.Companies
            .AnyAsync(x => x.Id == companyId, cancellationToken);

        if (!companyExists)
        {
            return Result.Failure<(IReadOnlyList<Guid>, IReadOnlyList<Guid>)>(
                "Company was not found.",
                ErrorType.Validation);
        }

        var distinctBranchIds = branchIds.Distinct().ToList();
        var distinctDepartmentIds = departmentIds.Distinct().ToList();

        if (distinctBranchIds.Count > 0)
        {
            var validBranchIds = await _dbContext.Branches
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && distinctBranchIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if (validBranchIds.Count != distinctBranchIds.Count)
            {
                return Result.Failure<(IReadOnlyList<Guid>, IReadOnlyList<Guid>)>(
                    "One or more branches do not belong to the specified company.",
                    ErrorType.Validation);
            }
        }

        if (distinctDepartmentIds.Count > 0)
        {
            var departments = await _dbContext.Departments
                .AsNoTracking()
                .Where(x => distinctDepartmentIds.Contains(x.Id))
                .Select(x => new { x.Id, CompanyId = x.Branch.CompanyId })
                .ToListAsync(cancellationToken);

            if (departments.Count != distinctDepartmentIds.Count ||
                departments.Any(x => x.CompanyId != companyId))
            {
                return Result.Failure<(IReadOnlyList<Guid>, IReadOnlyList<Guid>)>(
                    "One or more departments do not belong to the specified company.",
                    ErrorType.Validation);
            }
        }

        return Result.Success<(IReadOnlyList<Guid>, IReadOnlyList<Guid>)>(
            (distinctBranchIds, distinctDepartmentIds));
    }

    private static void ApplyMappings(
        Position position,
        IReadOnlyList<Guid> branchIds,
        IReadOnlyList<Guid> departmentIds)
    {
        foreach (var branchId in branchIds)
        {
            position.PositionBranches.Add(new PositionBranch
            {
                PositionId = position.Id,
                BranchId = branchId
            });
        }

        foreach (var departmentId in departmentIds)
        {
            position.PositionDepartments.Add(new PositionDepartment
            {
                PositionId = position.Id,
                DepartmentId = departmentId
            });
        }
    }

    private static PositionDto MapToDto(Position position) => new()
    {
        Id = position.Id,
        CompanyId = position.CompanyId,
        Code = position.Code,
        Name = position.Name,
        Description = position.Description,
        IsActive = position.IsActive,
        SortOrder = position.SortOrder,
        BranchIds = position.PositionBranches
            .Select(x => x.BranchId)
            .OrderBy(x => x)
            .ToList(),
        DepartmentIds = position.PositionDepartments
            .Select(x => x.DepartmentId)
            .OrderBy(x => x)
            .ToList(),
        CreatedAt = position.CreatedAt,
        UpdatedAt = position.UpdatedAt
    };
}
