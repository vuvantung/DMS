using DMS.Application.Abstractions;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Common;

public interface IOrganizationHierarchyValidator
{
    Task<Result> ValidateUserOrganizationAsync(
        Guid companyId,
        Guid branchId,
        Guid? departmentId,
        Guid positionId,
        CancellationToken cancellationToken);
}

public sealed class OrganizationHierarchyValidator : IOrganizationHierarchyValidator
{
    private readonly IDmsDbContext _dbContext;

    public OrganizationHierarchyValidator(IDmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result> ValidateUserOrganizationAsync(
        Guid companyId,
        Guid branchId,
        Guid? departmentId,
        Guid positionId,
        CancellationToken cancellationToken)
    {
        var companyExists = await _dbContext.Companies
            .AsNoTracking()
            .AnyAsync(x => x.Id == companyId, cancellationToken);

        if (!companyExists)
        {
            return Result.Failure("Company was not found.", ErrorType.Validation);
        }

        var branch = await _dbContext.Branches
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == branchId, cancellationToken);

        if (branch is null)
        {
            return Result.Failure("Branch was not found.", ErrorType.Validation);
        }

        if (branch.CompanyId != companyId)
        {
            return Result.Failure("Branch does not belong to the specified company.", ErrorType.Validation);
        }

        if (departmentId.HasValue)
        {
            var department = await _dbContext.Departments
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == departmentId.Value, cancellationToken);

            if (department is null)
            {
                return Result.Failure("Department was not found.", ErrorType.Validation);
            }

            if (department.BranchId != branchId)
            {
                return Result.Failure(
                    "Department does not belong to the specified branch.",
                    ErrorType.Validation);
            }
        }

        var position = await _dbContext.Positions
            .AsNoTracking()
            .Include(x => x.PositionBranches)
            .Include(x => x.PositionDepartments)
            .FirstOrDefaultAsync(x => x.Id == positionId, cancellationToken);

        if (position is null)
        {
            return Result.Failure("Position was not found.", ErrorType.Validation);
        }

        if (position.CompanyId != companyId)
        {
            return Result.Failure("Position does not belong to the specified company.", ErrorType.Validation);
        }

        if (!position.IsActive)
        {
            return Result.Failure("Position is inactive.", ErrorType.Validation);
        }

        if (departmentId.HasValue)
        {
            var mappedToDepartment = position.PositionDepartments
                .Any(x => x.DepartmentId == departmentId.Value);

            if (!mappedToDepartment)
            {
                return Result.Failure(
                    "Position is not available for the selected department.",
                    ErrorType.Validation);
            }
        }
        else
        {
            var mappedToBranch = position.PositionBranches
                .Any(x => x.BranchId == branchId);

            if (!mappedToBranch)
            {
                return Result.Failure(
                    "Position is not available for the selected branch.",
                    ErrorType.Validation);
            }
        }

        return Result.Success();
    }
}
