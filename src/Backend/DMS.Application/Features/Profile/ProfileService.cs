using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DMS.Application.Features.Profile;

public interface IProfileService
{
    Task<Result<MyProfileDto>> GetMyProfileAsync(CancellationToken cancellationToken);

    Task<Result<MyProfileDto>> UpdateMyProfileAsync(
        UpdateMyProfileRequest request,
        CancellationToken cancellationToken);

    Task<Result<MyProfileDto>> UpdateMyAvatarAsync(
        UpdateMyAvatarRequest request,
        CancellationToken cancellationToken);

    Task<Result> ChangeMyPasswordAsync(
        ChangeMyPasswordRequest request,
        CancellationToken cancellationToken);
}

public sealed class ProfileService : IProfileService
{
    private readonly IDmsDbContext _dbContext;
    private readonly ICurrentUser _currentUser;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuthTicketService _authTicketService;
    private readonly AuthenticationOptions _options;
    private readonly ILogger<ProfileService> _logger;

    public ProfileService(
        IDmsDbContext dbContext,
        ICurrentUser currentUser,
        IPasswordHasher passwordHasher,
        IAuthTicketService authTicketService,
        IOptions<AuthenticationOptions> options,
        ILogger<ProfileService> logger)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _passwordHasher = passwordHasher;
        _authTicketService = authTicketService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<MyProfileDto>> GetMyProfileAsync(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return Result.Failure<MyProfileDto>("Not authenticated.", ErrorType.Validation);
        }

        var user = await _dbContext.Users
            .AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Branch)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.Id == _currentUser.UserId.Value, cancellationToken);

        if (user is null)
        {
            return Result.NotFound<MyProfileDto>("User was not found.");
        }

        return Result.Success(MapToDto(user));
    }

    public async Task<Result<MyProfileDto>> UpdateMyProfileAsync(
        UpdateMyProfileRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return Result.Failure<MyProfileDto>("Not authenticated.", ErrorType.Validation);
        }

        var userId = _currentUser.UserId.Value;
        var user = await _dbContext.Users
            .Include(x => x.Company)
            .Include(x => x.Branch)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.NotFound<MyProfileDto>("User was not found.");
        }

        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        if (email is not null)
        {
            var emailTaken = await _dbContext.Users
                .AnyAsync(x => x.Email == email && x.Id != userId, cancellationToken);
            if (emailTaken)
            {
                return Result.Conflict<MyProfileDto>("A user with the same email already exists.");
            }
        }

        user.FullName = request.FullName.Trim();
        user.Email = email;
        user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
            ? null
            : request.PhoneNumber.Trim();
        user.Address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
        user.CitizenId = string.IsNullOrWhiteSpace(request.CitizenId)
            ? null
            : request.CitizenId.Trim();

        AuditHelper.SetUpdated(user, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} updated personal profile", userId);
        return Result.Success(MapToDto(user));
    }

    public async Task<Result<MyProfileDto>> UpdateMyAvatarAsync(
        UpdateMyAvatarRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return Result.Failure<MyProfileDto>("Not authenticated.", ErrorType.Validation);
        }

        var userId = _currentUser.UserId.Value;
        var user = await _dbContext.Users
            .Include(x => x.Company)
            .Include(x => x.Branch)
            .Include(x => x.Department)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.NotFound<MyProfileDto>("User was not found.");
        }

        var avatar = string.IsNullOrWhiteSpace(request.AvatarUrl) ? null : request.AvatarUrl.Trim();
        if (avatar is not null &&
            !avatar.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) &&
            !avatar.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !avatar.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure<MyProfileDto>(
                "Avatar must be an image data URL or http(s) URL.",
                ErrorType.Validation);
        }

        user.AvatarUrl = avatar;
        AuditHelper.SetUpdated(user, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} updated avatar", userId);
        return Result.Success(MapToDto(user));
    }

    public async Task<Result> ChangeMyPasswordAsync(
        ChangeMyPasswordRequest request,
        CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return Result.Failure("Not authenticated.", ErrorType.Validation);
        }

        var userId = _currentUser.UserId.Value;
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.NotFound("User was not found.");
        }

        if (string.IsNullOrWhiteSpace(user.PasswordHash) ||
            !_passwordHasher.VerifyPassword(user.PasswordHash, request.CurrentPassword))
        {
            return Result.Failure("Current password is incorrect.", ErrorType.Validation);
        }

        if (request.NewPassword.Length < _options.MinimumPasswordLength)
        {
            return Result.Failure(
                $"Password must be at least {_options.MinimumPasswordLength} characters.",
                ErrorType.Validation);
        }

        user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        AuditHelper.SetUpdated(user, DateTimeOffset.UtcNow);

        var utcNow = DateTimeOffset.UtcNow;
        var sessions = await _dbContext.UserSessions
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var session in sessions)
        {
            session.RevokedAtUtc = utcNow;
            session.RevokedReason = "PasswordChanged";
            AuditHelper.SetUpdated(session, utcNow);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _authTicketService.SignOutAsync(cancellationToken);

        _logger.LogInformation("User {UserId} changed password; sessions revoked", userId);
        return Result.Success();
    }

    private static MyProfileDto MapToDto(Domain.Entities.User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        FullName = user.FullName,
        PhoneNumber = user.PhoneNumber,
        Address = user.Address,
        CitizenId = user.CitizenId,
        AvatarUrl = user.AvatarUrl,
        CompanyId = user.CompanyId,
        CompanyName = user.Company?.Name,
        BranchId = user.BranchId,
        BranchName = user.Branch?.Name,
        DepartmentId = user.DepartmentId,
        DepartmentName = user.Department?.Name,
        PositionId = user.PositionId,
        PositionName = user.Position?.Name
    };
}
