using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Organization.Companies;

public interface ICompanyService
{
    Task<Result<IReadOnlyList<CompanyDto>>> GetAllAsync(CancellationToken cancellationToken);

    Task<Result<CompanyDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<CompanyDto>> CreateAsync(CreateCompanyRequest request, CancellationToken cancellationToken);

    Task<Result<CompanyDto>> UpdateAsync(Guid id, UpdateCompanyRequest request, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class CompanyService : ICompanyService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICompanyAccessScope _companyAccessScope;

    public CompanyService(IDmsDbContext dbContext, ICompanyAccessScope companyAccessScope)
    {
        _dbContext = dbContext;
        _companyAccessScope = companyAccessScope;
    }

    public async Task<Result<IReadOnlyList<CompanyDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var constrained = await _companyAccessScope.GetConstrainedCompanyIdAsync(cancellationToken);
        if (constrained.IsFailure)
        {
            return Result.Failure<IReadOnlyList<CompanyDto>>(constrained.Error!, constrained.ErrorType);
        }

        var query = _dbContext.Companies.AsNoTracking();

        if (constrained.Value.HasValue)
        {
            query = query.Where(x => x.Id == constrained.Value.Value);
        }

        var companies = await query
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<CompanyDto>>(companies.Select(MapToDto).ToList());
    }

    public async Task<Result<CompanyDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var access = await _companyAccessScope.EnsureCompanyAccessAsync(id, cancellationToken);
        if (access.IsFailure)
        {
            return Result.Failure<CompanyDto>(access.Error!, access.ErrorType);
        }

        var company = await _dbContext.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (company is null)
        {
            return Result.NotFound<CompanyDto>("Company was not found.");
        }

        return Result.Success(MapToDto(company));
    }

    public async Task<Result<CompanyDto>> CreateAsync(CreateCompanyRequest request, CancellationToken cancellationToken)
    {
        var constrained = await _companyAccessScope.GetConstrainedCompanyIdAsync(cancellationToken);
        if (constrained.IsFailure)
        {
            return Result.Failure<CompanyDto>(constrained.Error!, constrained.ErrorType);
        }

        if (constrained.Value.HasValue)
        {
            return Result.Failure<CompanyDto>(
                "Creating companies requires system-wide access.",
                ErrorType.Forbidden);
        }

        var codeExists = await _dbContext.Companies
            .AnyAsync(x => x.Code == request.Code, cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<CompanyDto>("A company with the same code already exists.");
        }

        var company = new Company
        {
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive
        };

        AuditHelper.SetCreated(company, DateTimeOffset.UtcNow);

        _dbContext.Companies.Add(company);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(company));
    }

    public async Task<Result<CompanyDto>> UpdateAsync(
        Guid id,
        UpdateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        var access = await _companyAccessScope.EnsureCompanyAccessAsync(id, cancellationToken);
        if (access.IsFailure)
        {
            return Result.Failure<CompanyDto>(access.Error!, access.ErrorType);
        }

        var company = await _dbContext.Companies
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (company is null)
        {
            return Result.NotFound<CompanyDto>("Company was not found.");
        }

        var codeExists = await _dbContext.Companies
            .AnyAsync(x => x.Code == request.Code && x.Id != id, cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<CompanyDto>("A company with the same code already exists.");
        }

        company.Code = request.Code;
        company.Name = request.Name;
        company.Description = request.Description;
        company.IsActive = request.IsActive;

        AuditHelper.SetUpdated(company, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(company));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var constrained = await _companyAccessScope.GetConstrainedCompanyIdAsync(cancellationToken);
        if (constrained.IsFailure)
        {
            return Result.Failure(constrained.Error!, constrained.ErrorType);
        }

        if (constrained.Value.HasValue)
        {
            return Result.Failure(
                "Deleting companies requires system-wide access.",
                ErrorType.Forbidden);
        }

        var company = await _dbContext.Companies
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (company is null)
        {
            return Result.NotFound("Company was not found.");
        }

        var hasBranches = await _dbContext.Branches
            .AnyAsync(x => x.CompanyId == id, cancellationToken);

        if (hasBranches)
        {
            return Result.Conflict("Cannot delete company while branches exist.");
        }

        var hasPositions = await _dbContext.Positions
            .AnyAsync(x => x.CompanyId == id, cancellationToken);

        if (hasPositions)
        {
            return Result.Conflict("Cannot delete company while positions exist.");
        }

        _dbContext.Companies.Remove(company);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static CompanyDto MapToDto(Company company) => new()
    {
        Id = company.Id,
        Code = company.Code,
        Name = company.Name,
        Description = company.Description,
        IsActive = company.IsActive,
        CreatedAt = company.CreatedAt,
        UpdatedAt = company.UpdatedAt
    };
}
