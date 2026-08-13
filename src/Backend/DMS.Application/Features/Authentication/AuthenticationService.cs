using DMS.Application.Abstractions;
using DMS.Application.Common;
using DMS.Application.Features.Authorization.PermissionEvaluation;
using DMS.Domain.Entities;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DMS.Application.Features.Authentication;

public interface IAuthenticationService
{
    Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken);

    Task<Result> LogoutAsync(CancellationToken cancellationToken);

    Task<Result<CurrentUserDto>> GetCurrentUserAsync(CancellationToken cancellationToken);

    Task<Result> ValidateActiveSessionAsync(CancellationToken cancellationToken);

    Task<Result> SetPasswordAsync(Guid userId, string password, CancellationToken cancellationToken);

    Task RevokeUserSessionsAsync(Guid userId, string reason, CancellationToken cancellationToken);
}

public sealed class AuthenticationService : IAuthenticationService
{
    private readonly IDmsDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuthTicketService _authTicketService;
    private readonly ICurrentUser _currentUser;
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly AuthenticationOptions _options;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        IDmsDbContext dbContext,
        IPasswordHasher passwordHasher,
        IAuthTicketService authTicketService,
        ICurrentUser currentUser,
        IPermissionEvaluator permissionEvaluator,
        IOptions<AuthenticationOptions> options,
        ILogger<AuthenticationService> logger)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _authTicketService = authTicketService;
        _currentUser = currentUser;
        _permissionEvaluator = permissionEvaluator;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<LoginResponse>> LoginAsync(
        LoginRequest request,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        var utcNow = DateTimeOffset.UtcNow;

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(x => x.Username == username, cancellationToken);

        // Generic failure message — do not reveal whether username exists.
        const string invalidCredentials = "Invalid username or password.";

        if (user is null)
        {
            _logger.LogWarning("Login failed for unknown username attempt");
            return Result.Failure<LoginResponse>(invalidCredentials, ErrorType.Validation);
        }

        if (!user.IsActive || user.IsLocked)
        {
            _logger.LogWarning("Login denied for inactive/locked user {UserId}", user.Id);
            return Result.Failure<LoginResponse>(invalidCredentials, ErrorType.Validation);
        }

        if (user.LockoutEndUtc is not null && user.LockoutEndUtc > utcNow)
        {
            _logger.LogWarning("Login denied for locked-out user {UserId}", user.Id);
            return Result.Failure<LoginResponse>(invalidCredentials, ErrorType.Validation);
        }

        if (string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            _logger.LogWarning("Login denied for user {UserId} without password", user.Id);
            return Result.Failure<LoginResponse>(invalidCredentials, ErrorType.Validation);
        }

        if (!_passwordHasher.VerifyPassword(user.PasswordHash, request.Password))
        {
            user.FailedLoginAttempts += 1;

            if (user.FailedLoginAttempts >= _options.MaxFailedLoginAttempts)
            {
                user.IsLocked = true;
                user.LockoutEndUtc = utcNow.AddMinutes(_options.LockoutMinutes);
                _logger.LogWarning(
                    "User {UserId} locked after {Attempts} failed login attempts",
                    user.Id,
                    user.FailedLoginAttempts);
            }

            AuditHelper.SetUpdated(user, utcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result.Failure<LoginResponse>(invalidCredentials, ErrorType.Validation);
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        user.IsLocked = false;
        user.LastLoginAtUtc = utcNow;
        AuditHelper.SetUpdated(user, utcNow);

        var expiresAt = request.RememberMe
            ? utcNow.AddDays(Math.Max(1, _options.RememberMeDurationDays))
            : utcNow.AddHours(Math.Max(1, _options.SessionDurationHours));

        var session = new UserSession
        {
            UserId = user.Id,
            SessionToken = Guid.NewGuid(),
            ExpiresAtUtc = expiresAt,
            IpAddress = Truncate(ipAddress, 64),
            UserAgent = Truncate(userAgent, 512),
            LastSeenAtUtc = utcNow
        };
        AuditHelper.SetCreated(session, utcNow);

        _dbContext.UserSessions.Add(session);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _authTicketService.SignInAsync(new AuthTicket
        {
            UserId = user.Id,
            SessionId = session.SessionToken,
            CompanyId = user.CompanyId,
            Username = user.Username,
            IsSystemAdmin = user.IsSystemAdmin,
            ExpiresAtUtc = expiresAt,
            IsPersistent = request.RememberMe
        }, cancellationToken);

        _logger.LogInformation("User {UserId} logged in successfully", user.Id);

        return Result.Success(new LoginResponse
        {
            UserId = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            CompanyId = user.CompanyId,
            IsSystemAdmin = user.IsSystemAdmin,
            SessionId = session.SessionToken,
            ExpiresAtUtc = expiresAt
        });
    }

    public async Task<Result> LogoutAsync(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.SessionId is null)
        {
            await _authTicketService.SignOutAsync(cancellationToken);
            return Result.Success();
        }

        var sessionToken = _currentUser.SessionId.Value;
        var session = await _dbContext.UserSessions
            .FirstOrDefaultAsync(x => x.SessionToken == sessionToken, cancellationToken);

        if (session is not null && session.RevokedAtUtc is null)
        {
            session.RevokedAtUtc = DateTimeOffset.UtcNow;
            session.RevokedReason = "Logout";
            AuditHelper.SetUpdated(session, DateTimeOffset.UtcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        await _authTicketService.SignOutAsync(cancellationToken);

        if (_currentUser.UserId is not null)
        {
            _logger.LogInformation("User {UserId} logged out", _currentUser.UserId);
        }

        return Result.Success();
    }

    public async Task<Result<CurrentUserDto>> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null || _currentUser.SessionId is null)
        {
            return Result.Failure<CurrentUserDto>("Not authenticated.", ErrorType.Validation);
        }

        var sessionValid = await ValidateActiveSessionAsync(cancellationToken);
        if (sessionValid.IsFailure)
        {
            return Result.Failure<CurrentUserDto>(sessionValid.Error!, sessionValid.ErrorType);
        }

        var user = await _dbContext.Users
            .AsNoTracking()
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.Id == _currentUser.UserId.Value, cancellationToken);

        if (user is null)
        {
            return Result.NotFound<CurrentUserDto>("User was not found.");
        }

        var permissions = await _permissionEvaluator.GetEffectivePermissionsAsync(
            user.Id,
            cancellationToken);

        if (permissions.IsFailure)
        {
            return Result.Failure<CurrentUserDto>(permissions.Error!, permissions.ErrorType);
        }

        return Result.Success(new CurrentUserDto
        {
            Id = user.Id,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            AvatarUrl = user.AvatarUrl,
            CompanyId = user.CompanyId,
            CompanyName = user.Company.Name,
            BranchId = user.BranchId,
            DepartmentId = user.DepartmentId,
            PositionId = user.PositionId,
            IsSystemAdmin = user.IsSystemAdmin,
            SessionId = _currentUser.SessionId.Value,
            Permissions = permissions.Value.Select(x => x.PermissionCode).ToList()
        });
    }

    public async Task<Result> ValidateActiveSessionAsync(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.SessionId is null || _currentUser.UserId is null)
        {
            return Result.Failure("Not authenticated.", ErrorType.Validation);
        }

        var utcNow = DateTimeOffset.UtcNow;
        var session = await _dbContext.UserSessions
            .FirstOrDefaultAsync(
                x => x.SessionToken == _currentUser.SessionId.Value && x.UserId == _currentUser.UserId.Value,
                cancellationToken);

        if (session is null || !session.IsActive(utcNow))
        {
            await _authTicketService.SignOutAsync(cancellationToken);
            return Result.Failure("Session is not active.", ErrorType.Validation);
        }

        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == _currentUser.UserId.Value, cancellationToken);

        if (user is null || !user.IsActive || user.IsLocked)
        {
            await _authTicketService.SignOutAsync(cancellationToken);
            return Result.Failure("Session is not active.", ErrorType.Validation);
        }

        session.LastSeenAtUtc = utcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> SetPasswordAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < _options.MinimumPasswordLength)
        {
            return Result.Failure(
                $"Password must be at least {_options.MinimumPasswordLength} characters.",
                ErrorType.Validation);
        }

        var user = await _dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

        if (user is null)
        {
            return Result.NotFound("User was not found.");
        }

        user.PasswordHash = _passwordHasher.HashPassword(password);
        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        AuditHelper.SetUpdated(user, DateTimeOffset.UtcNow);

        await RevokeUserSessionsAsync(userId, "PasswordChanged", cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Password set for user {UserId}", userId);
        return Result.Success();
    }

    public async Task RevokeUserSessionsAsync(
        Guid userId,
        string reason,
        CancellationToken cancellationToken)
    {
        var utcNow = DateTimeOffset.UtcNow;
        var sessions = await _dbContext.UserSessions
            .Where(x => x.UserId == userId && x.RevokedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var session in sessions)
        {
            session.RevokedAtUtc = utcNow;
            session.RevokedReason = Truncate(reason, 200);
            AuditHelper.SetUpdated(session, utcNow);
        }
    }

    private static string? Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Length <= maxLength ? value : value[..maxLength];
    }
}
