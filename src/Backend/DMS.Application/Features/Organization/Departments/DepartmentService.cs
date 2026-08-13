using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Organization.Departments;

public interface IDepartmentService
{
    Task<Result<IReadOnlyList<DepartmentDto>>> GetAllAsync(Guid? branchId, CancellationToken cancellationToken);

    Task<Result<DepartmentDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<DepartmentDto>> CreateAsync(CreateDepartmentRequest request, CancellationToken cancellationToken);

    Task<Result<DepartmentDto>> UpdateAsync(
        Guid id,
        UpdateDepartmentRequest request,
        CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class DepartmentService : IDepartmentService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICompanyAccessScope _companyAccessScope;

    public DepartmentService(IDmsDbContext dbContext, ICompanyAccessScope companyAccessScope)
    {
        _dbContext = dbContext;
        _companyAccessScope = companyAccessScope;
    }

    public async Task<Result<IReadOnlyList<DepartmentDto>>> GetAllAsync(
        Guid? branchId,
        CancellationToken cancellationToken)
    {
        var constrained = await _companyAccessScope.GetConstrainedCompanyIdAsync(cancellationToken);
        if (constrained.IsFailure)
        {
            return Result.Failure<IReadOnlyList<DepartmentDto>>(constrained.Error!, constrained.ErrorType);
        }

        var query = _dbContext.Departments
            .AsNoTracking()
            .AsQueryable();

        if (constrained.Value.HasValue)
        {
            query = query.Where(x => x.Branch.CompanyId == constrained.Value.Value);
        }

        if (branchId.HasValue)
        {
            if (constrained.Value.HasValue)
            {
                var branchOk = await _dbContext.Branches.AnyAsync(
                    x => x.Id == branchId.Value && x.CompanyId == constrained.Value.Value,
                    cancellationToken);
                if (!branchOk)
                {
                    return Result.Failure<IReadOnlyList<DepartmentDto>>(
                        "Access to this company is not allowed.",
                        ErrorType.Forbidden);
                }
            }

            query = query.Where(x => x.BranchId == branchId.Value);
        }

        var departments = await query
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<DepartmentDto>>(departments.Select(MapToDto).ToList());
    }

    public async Task<Result<DepartmentDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var department = await _dbContext.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (department is null)
        {
            return Result.NotFound<DepartmentDto>("Department was not found.");
        }

        return Result.Success(MapToDto(department));
    }

    public async Task<Result<DepartmentDto>> CreateAsync(
        CreateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var branchExists = await _dbContext.Branches
            .AnyAsync(x => x.Id == request.BranchId, cancellationToken);

        if (!branchExists)
        {
            return Result.Failure<DepartmentDto>("Branch was not found.", ErrorType.Validation);
        }

        var codeExists = await _dbContext.Departments
            .AnyAsync(
                x => x.BranchId == request.BranchId && x.Code == request.Code,
                cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<DepartmentDto>(
                "A department with the same code already exists in this branch.");
        }

        var maxOrder = await _dbContext.Departments
            .Where(x => x.BranchId == request.BranchId)
            .Select(x => (int?)x.SortOrder)
            .MaxAsync(cancellationToken);

        var department = new Department
        {
            BranchId = request.BranchId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive,
            SortOrder = (maxOrder ?? 0) + 1
        };

        AuditHelper.SetCreated(department, DateTimeOffset.UtcNow);

        _dbContext.Departments.Add(department);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(department));
    }

    public async Task<Result<DepartmentDto>> UpdateAsync(
        Guid id,
        UpdateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var department = await _dbContext.Departments
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (department is null)
        {
            return Result.NotFound<DepartmentDto>("Department was not found.");
        }

        var branchExists = await _dbContext.Branches
            .AnyAsync(x => x.Id == request.BranchId, cancellationToken);

        if (!branchExists)
        {
            return Result.Failure<DepartmentDto>("Branch was not found.", ErrorType.Validation);
        }

        var codeExists = await _dbContext.Departments
            .AnyAsync(
                x => x.BranchId == request.BranchId && x.Code == request.Code && x.Id != id,
                cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<DepartmentDto>(
                "A department with the same code already exists in this branch.");
        }

        department.BranchId = request.BranchId;
        department.Code = request.Code;
        department.Name = request.Name;
        department.Description = request.Description;
        department.IsActive = request.IsActive;
        department.SortOrder = request.SortOrder;

        AuditHelper.SetUpdated(department, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(department));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var department = await _dbContext.Departments
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (department is null)
        {
            return Result.NotFound("Department was not found.");
        }

        var hasPositionMappings = await _dbContext.PositionDepartments
            .AnyAsync(x => x.DepartmentId == id, cancellationToken);

        if (hasPositionMappings)
        {
            return Result.Conflict("Cannot delete department while position mappings exist.");
        }

        var hasUsers = await _dbContext.Users
            .AnyAsync(x => x.DepartmentId == id, cancellationToken);

        if (hasUsers)
        {
            return Result.Conflict("Cannot delete department while users exist.");
        }

        _dbContext.Departments.Remove(department);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static DepartmentDto MapToDto(Department department) => new()
    {
        Id = department.Id,
        BranchId = department.BranchId,
        Code = department.Code,
        Name = department.Name,
        Description = department.Description,
        IsActive = department.IsActive,
        SortOrder = department.SortOrder,
        CreatedAt = department.CreatedAt,
        UpdatedAt = department.UpdatedAt
    };
}
