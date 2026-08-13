using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Authorization.Roles;

public interface IRoleService
{
    Task<Result<IReadOnlyList<RoleDto>>> GetAllAsync(Guid? companyId, CancellationToken cancellationToken);

    Task<Result<RoleDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<RoleDto>> CreateAsync(CreateRoleRequest request, CancellationToken cancellationToken);

    Task<Result<RoleDto>> UpdateAsync(Guid id, UpdateRoleRequest request, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class RoleService : IRoleService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICompanyAccessScope _companyAccessScope;

    public RoleService(IDmsDbContext dbContext, ICompanyAccessScope companyAccessScope)
    {
        _dbContext = dbContext;
        _companyAccessScope = companyAccessScope;
    }

    public async Task<Result<IReadOnlyList<RoleDto>>> GetAllAsync(
        Guid? companyId,
        CancellationToken cancellationToken)
    {
        var filter = await CompanyAccessFilter.ResolveListCompanyFilterAsync(
            _companyAccessScope,
            companyId,
            cancellationToken);
        if (filter.IsFailure)
        {
            return Result.Failure<IReadOnlyList<RoleDto>>(filter.Error!, filter.ErrorType);
        }

        var query = _dbContext.Roles.AsNoTracking();

        if (filter.Value.HasValue)
        {
            query = query.Where(x => x.CompanyId == filter.Value.Value);
        }

        var roles = await query
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<RoleDto>>(roles.Select(MapToDto).ToList());
    }

    public async Task<Result<RoleDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var role = await _dbContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (role is null)
        {
            return Result.NotFound<RoleDto>("Role was not found.");
        }

        return Result.Success(MapToDto(role));
    }

    public async Task<Result<RoleDto>> CreateAsync(CreateRoleRequest request, CancellationToken cancellationToken)
    {
        var access = await _companyAccessScope.EnsureCompanyAccessAsync(request.CompanyId, cancellationToken);
        if (access.IsFailure)
        {
            return Result.Failure<RoleDto>(access.Error!, access.ErrorType);
        }

        var companyExists = await _dbContext.Companies
            .AnyAsync(x => x.Id == request.CompanyId, cancellationToken);

        if (!companyExists)
        {
            return Result.Failure<RoleDto>("Company was not found.", ErrorType.Validation);
        }

        var codeExists = await _dbContext.Roles
            .AnyAsync(
                x => x.CompanyId == request.CompanyId && x.Code == request.Code,
                cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<RoleDto>("A role with the same code already exists in this company.");
        }

        var role = new Role
        {
            CompanyId = request.CompanyId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            IsActive = request.IsActive
        };

        AuditHelper.SetCreated(role, DateTimeOffset.UtcNow);

        _dbContext.Roles.Add(role);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(role));
    }

    public async Task<Result<RoleDto>> UpdateAsync(
        Guid id,
        UpdateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var role = await _dbContext.Roles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (role is null)
        {
            return Result.NotFound<RoleDto>("Role was not found.");
        }

        // CompanyId is immutable on update.
        var codeExists = await _dbContext.Roles
            .AnyAsync(
                x => x.CompanyId == role.CompanyId && x.Code == request.Code && x.Id != id,
                cancellationToken);

        if (codeExists)
        {
            return Result.Conflict<RoleDto>("A role with the same code already exists in this company.");
        }

        role.Code = request.Code;
        role.Name = request.Name;
        role.Description = request.Description;
        role.IsActive = request.IsActive;

        AuditHelper.SetUpdated(role, DateTimeOffset.UtcNow);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(role));
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var role = await _dbContext.Roles
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (role is null)
        {
            return Result.NotFound("Role was not found.");
        }

        var hasRolePermissions = await _dbContext.RolePermissions
            .AnyAsync(x => x.RoleId == id, cancellationToken);

        if (hasRolePermissions)
        {
            return Result.Conflict("Cannot delete role while role permissions exist.");
        }

        var hasUserRoles = await _dbContext.UserRoles
            .AnyAsync(x => x.RoleId == id, cancellationToken);

        if (hasUserRoles)
        {
            return Result.Conflict("Cannot delete role while user role assignments exist.");
        }

        _dbContext.Roles.Remove(role);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static RoleDto MapToDto(Role role) => new()
    {
        Id = role.Id,
        CompanyId = role.CompanyId,
        Code = role.Code,
        Name = role.Name,
        Description = role.Description,
        IsActive = role.IsActive,
        CreatedAt = role.CreatedAt,
        UpdatedAt = role.UpdatedAt
    };
}
