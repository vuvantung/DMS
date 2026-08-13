using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Application.Features.Authentication;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DMS.Application.Features.Users;

public interface IUserService
{
    Task<Result<IReadOnlyList<UserDto>>> GetAllAsync(Guid? companyId, CancellationToken cancellationToken);

    Task<Result<UserDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Result<UserDto>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);

    Task<Result<UserDto>> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken);

    Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public sealed class UserService : IUserService
{
    private readonly IDmsDbContext _dbContext;
    private readonly IOrganizationHierarchyValidator _organizationHierarchyValidator;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuthenticationService _authenticationService;
    private readonly ICompanyAccessScope _companyAccessScope;
    private readonly AuthenticationOptions _authOptions;

    public UserService(
        IDmsDbContext dbContext,
        IOrganizationHierarchyValidator organizationHierarchyValidator,
        IPasswordHasher passwordHasher,
        IAuthenticationService authenticationService,
        ICompanyAccessScope companyAccessScope,
        IOptions<AuthenticationOptions> authOptions)
    {
        _dbContext = dbContext;
        _organizationHierarchyValidator = organizationHierarchyValidator;
        _passwordHasher = passwordHasher;
        _authenticationService = authenticationService;
        _companyAccessScope = companyAccessScope;
        _authOptions = authOptions.Value;
    }

    public async Task<Result<IReadOnlyList<UserDto>>> GetAllAsync(
        Guid? companyId,
        CancellationToken cancellationToken)
    {
        var filter = await CompanyAccessFilter.ResolveListCompanyFilterAsync(
            _companyAccessScope,
            companyId,
            cancellationToken);
        if (filter.IsFailure)
        {
            return Result.Failure<IReadOnlyList<UserDto>>(filter.Error!, filter.ErrorType);
        }

        var query = _dbContext.Users
            .AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Branch)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .AsQueryable();

        if (filter.Value.HasValue)
        {
            query = query.Where(x => x.CompanyId == filter.Value.Value);
        }

        var users = await query
            .OrderBy(x => x.Username)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<UserDto>>(users.Select(MapToDto).ToList());
    }

    public async Task<Result<UserDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Branch)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (user is null)
        {
            return Result.NotFound<UserDto>("User was not found.");
        }

        var access = await _companyAccessScope.EnsureCompanyAccessAsync(user.CompanyId, cancellationToken);
        if (access.IsFailure)
        {
            return Result.Failure<UserDto>(access.Error!, access.ErrorType);
        }

        return Result.Success(MapToDto(user));
    }

    public async Task<Result<UserDto>> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var access = await _companyAccessScope.EnsureCompanyAccessAsync(request.CompanyId, cancellationToken);
        if (access.IsFailure)
        {
            return Result.Failure<UserDto>(access.Error!, access.ErrorType);
        }

        var hierarchyResult = await _organizationHierarchyValidator.ValidateUserOrganizationAsync(
            request.CompanyId,
            request.BranchId,
            request.DepartmentId,
            request.PositionId,
            cancellationToken);

        if (hierarchyResult.IsFailure)
        {
            return Result.Failure<UserDto>(hierarchyResult.Error!, hierarchyResult.ErrorType);
        }

        var usernameExists = await _dbContext.Users
            .AnyAsync(x => x.Username == request.Username, cancellationToken);

        if (usernameExists)
        {
            return Result.Conflict<UserDto>("A user with the same username already exists.");
        }

        var email = NormalizeEmail(request.Email);

        if (email is not null)
        {
            var emailExists = await _dbContext.Users
                .AnyAsync(x => x.Email == email, cancellationToken);

            if (emailExists)
            {
                return Result.Conflict<UserDto>("A user with the same email already exists.");
            }
        }

        string? passwordHash = null;
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            if (request.Password.Length < _authOptions.MinimumPasswordLength)
            {
                return Result.Failure<UserDto>(
                    $"Password must be at least {_authOptions.MinimumPasswordLength} characters.",
                    ErrorType.Validation);
            }

            passwordHash = _passwordHasher.HashPassword(request.Password);
        }

        var user = new User
        {
            Username = request.Username,
            Email = email,
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            CompanyId = request.CompanyId,
            BranchId = request.BranchId,
            DepartmentId = request.DepartmentId,
            PositionId = request.PositionId,
            IsActive = request.IsActive,
            IsLocked = false,
            PasswordHash = passwordHash
        };

        AuditHelper.SetCreated(user, DateTimeOffset.UtcNow);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(user.Id, cancellationToken);
    }

    public async Task<Result<UserDto>> UpdateAsync(
        Guid id,
        UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (user is null)
        {
            return Result.NotFound<UserDto>("User was not found.");
        }

        var existingAccess = await _companyAccessScope.EnsureCompanyAccessAsync(
            user.CompanyId,
            cancellationToken);
        if (existingAccess.IsFailure)
        {
            return Result.Failure<UserDto>(existingAccess.Error!, existingAccess.ErrorType);
        }

        var targetAccess = await _companyAccessScope.EnsureCompanyAccessAsync(
            request.CompanyId,
            cancellationToken);
        if (targetAccess.IsFailure)
        {
            return Result.Failure<UserDto>(targetAccess.Error!, targetAccess.ErrorType);
        }

        var hierarchyResult = await _organizationHierarchyValidator.ValidateUserOrganizationAsync(
            request.CompanyId,
            request.BranchId,
            request.DepartmentId,
            request.PositionId,
            cancellationToken);

        if (hierarchyResult.IsFailure)
        {
            return Result.Failure<UserDto>(hierarchyResult.Error!, hierarchyResult.ErrorType);
        }

        var usernameExists = await _dbContext.Users
            .AnyAsync(x => x.Username == request.Username && x.Id != id, cancellationToken);

        if (usernameExists)
        {
            return Result.Conflict<UserDto>("A user with the same username already exists.");
        }

        var email = NormalizeEmail(request.Email);

        if (email is not null)
        {
            var emailExists = await _dbContext.Users
                .AnyAsync(x => x.Email == email && x.Id != id, cancellationToken);

            if (emailExists)
            {
                return Result.Conflict<UserDto>("A user with the same email already exists.");
            }
        }

        var wasLocked = user.IsLocked;

        user.Username = request.Username;
        user.Email = email;
        user.FullName = request.FullName;
        user.PhoneNumber = request.PhoneNumber;
        user.CompanyId = request.CompanyId;
        user.BranchId = request.BranchId;
        user.DepartmentId = request.DepartmentId;
        user.PositionId = request.PositionId;
        user.IsActive = request.IsActive;
        user.IsLocked = request.IsLocked;

        AuditHelper.SetUpdated(user, DateTimeOffset.UtcNow);

        if ((!wasLocked && request.IsLocked) || !request.IsActive)
        {
            await _authenticationService.RevokeUserSessionsAsync(
                user.Id,
                request.IsLocked ? "UserLocked" : "UserInactive",
                cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(user.Id, cancellationToken);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (user is null)
        {
            return Result.NotFound("User was not found.");
        }

        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static string? NormalizeEmail(string? email) =>
        string.IsNullOrWhiteSpace(email) ? null : email.Trim();

    private static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        FullName = user.FullName,
        PhoneNumber = user.PhoneNumber,
        CompanyId = user.CompanyId,
        CompanyName = user.Company?.Name,
        BranchId = user.BranchId,
        BranchName = user.Branch?.Name,
        DepartmentId = user.DepartmentId,
        DepartmentName = user.Department?.Name,
        PositionId = user.PositionId,
        PositionName = user.Position?.Name,
        IsActive = user.IsActive,
        IsLocked = user.IsLocked,
        IsSystemAdmin = user.IsSystemAdmin,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };
}
