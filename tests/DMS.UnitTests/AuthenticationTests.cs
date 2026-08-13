using DMS.Application.Common;
using DMS.Application.Features.Authentication;
using DMS.Application.Features.Organization.Branches;
using DMS.Application.Features.Organization.Companies;
using DMS.Application.Features.Organization.Departments;
using DMS.Application.Features.Organization.Positions;
using DMS.Application.Features.Users;
using DMS.Domain.Entities;
using DMS.Persistence.DbContexts;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.UnitTests;

public sealed class AuthenticationTests : IDisposable
{
    private readonly DmsDbContext _dbContext;
    private readonly UserService _users;
    private readonly CompanyService _companies;
    private readonly BranchService _branches;
    private readonly DepartmentService _departments;
    private readonly PositionService _positions;
    private readonly FakeCurrentUser _currentUser;
    private readonly AuthenticationService _auth;

    public AuthenticationTests()
    {
        var options = new DbContextOptionsBuilder<DmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new DmsDbContext(options);
        _dbContext.Database.EnsureCreated();

        _currentUser = new FakeCurrentUser();
        _auth = TestServiceFactory.CreateAuthenticationService(_dbContext, _currentUser);
        _users = TestServiceFactory.CreateUserService(_dbContext);
        _companies = new CompanyService(_dbContext, new UnrestrictedCompanyAccessScope());
        _branches = new BranchService(_dbContext, new UnrestrictedCompanyAccessScope());
        _departments = new DepartmentService(_dbContext, new UnrestrictedCompanyAccessScope());
        _positions = new PositionService(_dbContext, new UnrestrictedCompanyAccessScope());
    }

    public void Dispose() => _dbContext.Dispose();

    [Fact]
    public async Task Login_With_RememberMe_Uses_Longer_Session()
    {
        await CreateUserWithPasswordAsync("carol", "Password1!");
        var before = DateTimeOffset.UtcNow;

        var result = await _auth.LoginAsync(
            new LoginRequest
            {
                Username = "carol",
                Password = "Password1!",
                RememberMe = true
            },
            null,
            null,
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.ExpiresAtUtc >= before.AddDays(13));
        Assert.True(result.Value.ExpiresAtUtc <= before.AddDays(15));
    }

    [Fact]
    public async Task Login_Without_RememberMe_Uses_Short_Session()
    {
        await CreateUserWithPasswordAsync("dave", "Password1!");
        var before = DateTimeOffset.UtcNow;

        var result = await _auth.LoginAsync(
            new LoginRequest
            {
                Username = "dave",
                Password = "Password1!",
                RememberMe = false
            },
            null,
            null,
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.ExpiresAtUtc <= before.AddHours(9));
        Assert.True(result.Value.ExpiresAtUtc >= before.AddHours(7));
    }


    [Fact]
    public async Task Login_With_Wrong_Password_Fails_Without_Revealing_User()
    {
        await CreateUserWithPasswordAsync("alice", "Password1!");

        var result = await _auth.LoginAsync(
            new LoginRequest { Username = "alice", Password = "WrongPass1" },
            null,
            null,
            CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Invalid username or password.", result.Error);
    }

    [Fact]
    public async Task Login_Locks_After_Max_Failed_Attempts()
    {
        var user = await CreateUserWithPasswordAsync("bob", "Password1!");

        for (var i = 0; i < 5; i++)
        {
            await _auth.LoginAsync(
                new LoginRequest { Username = "bob", Password = "bad" },
                null,
                null,
                CancellationToken.None);
        }

        await _dbContext.Entry(await _dbContext.Users.SingleAsync(x => x.Id == user.Id)).ReloadAsync();
        var lockedUser = await _dbContext.Users.SingleAsync(x => x.Id == user.Id);
        Assert.True(lockedUser.IsLocked);
        Assert.NotNull(lockedUser.LockoutEndUtc);

        var login = await _auth.LoginAsync(
            new LoginRequest { Username = "bob", Password = "Password1!" },
            null,
            null,
            CancellationToken.None);

        Assert.True(login.IsFailure);
    }

    [Fact]
    public async Task Logout_Revokes_Session()
    {
        var user = await CreateUserWithPasswordAsync("carol", "Password1!");
        var login = await _auth.LoginAsync(
            new LoginRequest { Username = "carol", Password = "Password1!" },
            null,
            null,
            CancellationToken.None);

        Assert.True(login.IsSuccess);

        _currentUser.IsAuthenticated = true;
        _currentUser.UserId = user.Id;
        _currentUser.SessionId = login.Value.SessionId;
        _currentUser.CompanyId = user.CompanyId;
        _currentUser.Username = user.Username;

        var logout = await _auth.LogoutAsync(CancellationToken.None);
        Assert.True(logout.IsSuccess);

        var session = await _dbContext.UserSessions.SingleAsync(x => x.SessionToken == login.Value.SessionId);
        Assert.NotNull(session.RevokedAtUtc);
        Assert.Equal("Logout", session.RevokedReason);
    }

    [Fact]
    public async Task Inactive_User_Cannot_Login()
    {
        var user = await CreateUserWithPasswordAsync("dave", "Password1!");
        var entity = await _dbContext.Users.SingleAsync(x => x.Id == user.Id);
        entity.IsActive = false;
        await _dbContext.SaveChangesAsync();

        var result = await _auth.LoginAsync(
            new LoginRequest { Username = "dave", Password = "Password1!" },
            null,
            null,
            CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    private async Task<UserDto> CreateUserWithPasswordAsync(string username, string password)
    {
        var company = (await _companies.CreateAsync(new CreateCompanyRequest
        {
            Code = $"{username}C",
            Name = username,
            IsActive = true
        }, CancellationToken.None)).Value;

        var branch = (await _branches.CreateAsync(new CreateBranchRequest
        {
            CompanyId = company.Id,
            Code = "B1",
            Name = "Branch",
            IsActive = true
        }, CancellationToken.None)).Value;

        var department = (await _departments.CreateAsync(new CreateDepartmentRequest
        {
            BranchId = branch.Id,
            Code = "D1",
            Name = "Dept",
            IsActive = true
        }, CancellationToken.None)).Value;

        var position = (await _positions.CreateAsync(new CreatePositionRequest
        {
            CompanyId = company.Id,
            Code = "P1",
            Name = "Pos",
            IsActive = true,
            DepartmentIds = [department.Id]
        }, CancellationToken.None)).Value;

        var user = await _users.CreateAsync(new CreateUserRequest
        {
            Username = username,
            FullName = username,
            CompanyId = company.Id,
            BranchId = branch.Id,
            DepartmentId = department.Id,
            PositionId = position.Id,
            IsActive = true,
            Password = password
        }, CancellationToken.None);

        Assert.True(user.IsSuccess);
        return user.Value;
    }
}
