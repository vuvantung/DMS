using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.Application.Features.Authorization.UserRoles;

public interface IUserRoleService
{
    Task<Result<IReadOnlyList<UserRoleDto>>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<Result<UserRoleDto>> AssignAsync(
        Guid userId,
        AssignUserRoleRequest request,
        CancellationToken cancellationToken);

    Task<Result> RemoveAsync(Guid userRoleId, CancellationToken cancellationToken);
}

public sealed class UserRoleService : IUserRoleService
{
    private readonly IDmsDbContext _dbContext;

    public UserRoleService(IDmsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<IReadOnlyList<UserRoleDto>>> GetByUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var userExists = await _dbContext.Users
            .AnyAsync(x => x.Id == userId, cancellationToken);

        if (!userExists)
        {
            return Result.NotFound<IReadOnlyList<UserRoleDto>>("User was not found.");
        }

        var userRoles = await _dbContext.UserRoles
            .AsNoTracking()
            .Include(x => x.Role)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Role.Code)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<UserRoleDto>>(userRoles.Select(MapToDto).ToList());
    }

    public async Task<Result<UserRoleDto>> AssignAsync(
        Guid userId,
        AssignUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.NotFound<UserRoleDto>("User was not found.");
        }

        var role = await _dbContext.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.RoleId, cancellationToken);

        if (role is null)
        {
            return Result.Failure<UserRoleDto>("Role was not found.", ErrorType.Validation);
        }

        if (role.CompanyId != user.CompanyId)
        {
            return Result.Failure<UserRoleDto>(
                "Role company must match the user's company.",
                ErrorType.Validation);
        }

        var duplicate = await _dbContext.UserRoles
            .AnyAsync(
                x => x.UserId == userId && x.RoleId == request.RoleId,
                cancellationToken);

        if (duplicate)
        {
            return Result.Conflict<UserRoleDto>("This role is already assigned to the user.");
        }

        var userRole = new UserRole
        {
            UserId = userId,
            RoleId = request.RoleId
        };

        AuditHelper.SetCreated(userRole, DateTimeOffset.UtcNow);

        _dbContext.UserRoles.Add(userRole);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(new UserRoleDto
        {
            Id = userRole.Id,
            UserId = userRole.UserId,
            RoleId = userRole.RoleId,
            RoleCode = role.Code,
            RoleName = role.Name,
            CompanyId = role.CompanyId,
            CreatedAt = userRole.CreatedAt,
            UpdatedAt = userRole.UpdatedAt
        });
    }

    public async Task<Result> RemoveAsync(Guid userRoleId, CancellationToken cancellationToken)
    {
        var userRole = await _dbContext.UserRoles
            .FirstOrDefaultAsync(x => x.Id == userRoleId, cancellationToken);

        if (userRole is null)
        {
            return Result.NotFound("User role was not found.");
        }

        _dbContext.UserRoles.Remove(userRole);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static UserRoleDto MapToDto(UserRole userRole) => new()
    {
        Id = userRole.Id,
        UserId = userRole.UserId,
        RoleId = userRole.RoleId,
        RoleCode = userRole.Role.Code,
        RoleName = userRole.Role.Name,
        CompanyId = userRole.Role.CompanyId,
        CreatedAt = userRole.CreatedAt,
        UpdatedAt = userRole.UpdatedAt
    };
}
