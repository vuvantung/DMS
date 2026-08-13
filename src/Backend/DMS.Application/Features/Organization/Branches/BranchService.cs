using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Organization.Branches;

public interface IBranchService
{
    Task<Result<IReadOnlyList<BranchDto>>> GetAllAsync(Guid? companyId, CancellationToken cancellationToken);

    Task<Result<BranchDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<BranchDto>> CreateAsync(CreateBranchRequest request, CancellationToken cancellationToken);

    Task<Result<BranchDto>> UpdateAsync(Guid id, UpdateBranchRequest request, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class BranchService : IBranchService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICompanyAccessScope _companyAccessScope;

    public BranchService(IDmsDbContext dbContext, ICompanyAccessScope companyAccessScope)
    {
        _dbContext = dbContext;
        _companyAccessScope = companyAccessScope;
    }

    public async Task<Result<IReadOnlyList<BranchDto>>> GetAllAsync(
        Guid? companyId,
        CancellationToken cancellationToken)
    {
        var filter = await CompanyAccessFilter.ResolveListCompanyFilterAsync(
            _companyAccessScope,
            companyId,
            cancellationToken);
        if (filter.IsFailure)
        {
            return Result.Failure<IReadOnlyList<BranchDto>>(filter.Error!, filter.ErrorType);
        }

        var query = _dbContext.Branches.AsNoTracking();

        if (filter.Value.HasValue)
        {
            query = query.Where(x => x.CompanyId == filter.Value.Value);
        }

        var branches = await query
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<BranchDto>>(branches.Select(MapToDto).ToList());
    }

    public async Task<Result<BranchDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var branch = await _dbContext.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (branch is null)
        {
            return Result.NotFound<BranchDto>("Branch was not found.");
        }

        return Result.Success(MapToDto(branch));
    }

    public async Task<Result<BranchDto>> CreateAsync(CreateBranchRequest request, CancellationToken cancellationToken)
    {
        var access = await _companyAccessScope.EnsureCompanyAccessAsync(request.CompanyId, cancellationToken);
        if (access.IsFailure)
        {
            return Result.Failure<BranchDto>(access.Error!, access.ErrorType);
        }

        var companyExists = await _dbContext.Companies
            .AnyAsync(x => x.Id == request.CompanyId, cancellationToken);

        if (!companyExists)
        {
            return Result.Failure<BranchDto>("Company was not found.", ErrorType.Validation);
        }

        var codeExists = await _dbContext.Branches
            .AnyAsync(
                x => x.CompanyId == request.CompanyId && x.Code == request.Code,
                cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<BranchDto>("A branch with the same code already exists in this company.");
        }

        var maxOrder = await _dbContext.Branches
            .Where(x => x.CompanyId == request.CompanyId)
            .Select(x => (int?)x.SortOrder)
            .MaxAsync(cancellationToken);

        var branch = new Branch
        {
            CompanyId = request.CompanyId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive,
            SortOrder = (maxOrder ?? 0) + 1
        };

        AuditHelper.SetCreated(branch, DateTimeOffset.UtcNow);

        _dbContext.Branches.Add(branch);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(branch));
    }

    public async Task<Result<BranchDto>> UpdateAsync(
        Guid id,
        UpdateBranchRequest request,
        CancellationToken cancellationToken)
    {
        var branch = await _dbContext.Branches
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (branch is null)
        {
            return Result.NotFound<BranchDto>("Branch was not found.");
        }

        var companyExists = await _dbContext.Companies
            .AnyAsync(x => x.Id == request.CompanyId, cancellationToken);

        if (!companyExists)
        {
            return Result.Failure<BranchDto>("Company was not found.", ErrorType.Validation);
        }

        var codeExists = await _dbContext.Branches
            .AnyAsync(
                x => x.CompanyId == request.CompanyId && x.Code == request.Code && x.Id != id,
                cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<BranchDto>("A branch with the same code already exists in this company.");
        }

        branch.CompanyId = request.CompanyId;
        branch.Code = request.Code;
        branch.Name = request.Name;
        branch.Description = request.Description;
        branch.IsActive = request.IsActive;
        branch.SortOrder = request.SortOrder;

        AuditHelper.SetUpdated(branch, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(branch));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var branch = await _dbContext.Branches
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (branch is null)
        {
            return Result.NotFound("Branch was not found.");
        }

        var hasDepartments = await _dbContext.Departments
            .AnyAsync(x => x.BranchId == id, cancellationToken);

        if (hasDepartments)
        {
            return Result.Conflict("Cannot delete branch while departments exist.");
        }

        var hasPositionMappings = await _dbContext.PositionBranches
            .AnyAsync(x => x.BranchId == id, cancellationToken);

        if (hasPositionMappings)
        {
            return Result.Conflict("Cannot delete branch while position mappings exist.");
        }

        var hasUsers = await _dbContext.Users
            .AnyAsync(x => x.BranchId == id, cancellationToken);

        if (hasUsers)
        {
            return Result.Conflict("Cannot delete branch while users exist.");
        }

        _dbContext.Branches.Remove(branch);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static BranchDto MapToDto(Branch branch) => new()
    {
        Id = branch.Id,
        CompanyId = branch.CompanyId,
        Code = branch.Code,
        Name = branch.Name,
        Description = branch.Description,
        IsActive = branch.IsActive,
        SortOrder = branch.SortOrder,
        CreatedAt = branch.CreatedAt,
        UpdatedAt = branch.UpdatedAt
    };
}
