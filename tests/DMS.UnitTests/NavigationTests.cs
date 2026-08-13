using DMS.Application.Common;
using DMS.Application.Features.Authorization.RolePermissions;
using DMS.Application.Features.Authorization.Roles;
using DMS.Application.Features.Authorization.UserRoles;
using DMS.Application.Features.Navigation.AuthorizedNavigation;
using DMS.Application.Features.Navigation.FunctionGroups;
using DMS.Application.Features.Navigation.Menus;
using DMS.Application.Features.Organization.Branches;
using DMS.Application.Features.Organization.Companies;
using DMS.Application.Features.Organization.Departments;
using DMS.Application.Features.Organization.Positions;
using DMS.Application.Features.Users;
using DMS.Domain.Constants;
using DMS.Persistence.DbContexts;
using DMS.Persistence.Seed;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.UnitTests;

public sealed class NavigationTests : IDisposable
{
    private readonly DmsDbContext _dbContext;
    private readonly CompanyService _companies;
    private readonly BranchService _branches;
    private readonly DepartmentService _departments;
    private readonly PositionService _positions;
    private readonly UserService _users;
    private readonly RoleService _roles;
    private readonly RolePermissionService _rolePermissions;
    private readonly UserRoleService _userRoles;
    private readonly FunctionGroupService _functionGroups;
    private readonly MenuService _menus;
    private readonly NavigationService _navigation;

    public NavigationTests()
    {
        var options = new DbContextOptionsBuilder<DmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new DmsDbContext(options);
        _dbContext.Database.EnsureCreated();

        _companies = new CompanyService(_dbContext, new UnrestrictedCompanyAccessScope());
        _branches = new BranchService(_dbContext, new UnrestrictedCompanyAccessScope());
        _departments = new DepartmentService(_dbContext, new UnrestrictedCompanyAccessScope());
        _positions = new PositionService(_dbContext, new UnrestrictedCompanyAccessScope());
        _users = TestServiceFactory.CreateUserService(_dbContext);
        _roles = new RoleService(_dbContext, new UnrestrictedCompanyAccessScope());
        _rolePermissions = new RolePermissionService(_dbContext);
        _userRoles = new UserRoleService(_dbContext);
        _functionGroups = new FunctionGroupService(
            _dbContext,
            new FakeCurrentUser { IsAuthenticated = true, UserId = Guid.NewGuid(), IsSystemAdmin = true });
        _menus = new MenuService(
            _dbContext,
            new FakeCurrentUser { IsAuthenticated = true, UserId = Guid.NewGuid(), IsSystemAdmin = true });
        _navigation = new NavigationService(
            _dbContext,
            new DMS.Application.Features.Authorization.PermissionEvaluation.PermissionEvaluator(_dbContext));
    }

    public void Dispose() => _dbContext.Dispose();

    [Fact]
    public async Task Seeded_Navigation_Catalog_Exists()
    {
        Assert.Equal(NavigationSeedIds.FunctionGroups.Count, await _dbContext.FunctionGroups.CountAsync());
        Assert.Equal(NavigationSeedIds.Menus.Count, await _dbContext.Menus.CountAsync());
        Assert.Equal(NavigationSeedIds.MenuPermissionLinks.Count, await _dbContext.MenuPermissions.CountAsync());
    }

    [Fact]
    public async Task Authorized_Navigation_Always_Includes_Home_Without_Permissions()
    {
        var userId = await CreateUserAsync("navuser1");

        var result = await _navigation.GetAuthorizedNavigationAsync(userId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Contains(result.Value, g => g.Code == "HOME");
        Assert.Contains(result.Value.SelectMany(g => g.Menus), m => m.Code == "HOME" && m.Path == "/");
        Assert.DoesNotContain(result.Value.SelectMany(g => g.Menus), m => m.Code == "USERS");
    }

    [Fact]
    public async Task Authorized_Navigation_Includes_Menus_Matching_Permissions()
    {
        var org = await CreateOrgWithUserAsync("N");
        var role = (await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = org.CompanyId,
            Code = "NAVROLE",
            Name = "Nav Role",
            IsActive = true
        }, CancellationToken.None)).Value;

        var userViewId = await _dbContext.Permissions
            .Where(x => x.Code == PermissionCodes.UserView)
            .Select(x => x.Id)
            .SingleAsync();

        await _rolePermissions.AssignAsync(role.Id, new AssignRolePermissionRequest
        {
            PermissionId = userViewId,
            DataScope = DataScope.Company
        }, CancellationToken.None);

        await _userRoles.AssignAsync(org.UserId, new AssignUserRoleRequest { RoleId = role.Id }, CancellationToken.None);

        var result = await _navigation.GetAuthorizedNavigationAsync(org.UserId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Contains(result.Value.SelectMany(g => g.Menus), m => m.Code == "HOME");
        Assert.Contains(result.Value.SelectMany(g => g.Menus), m => m.Code == "USERS" && m.Path == "/users");
        Assert.DoesNotContain(result.Value.SelectMany(g => g.Menus), m => m.Code == "ROLES");
    }

    [Fact]
    public async Task Duplicate_FunctionGroup_Code_Returns_Conflict()
    {
        await _functionGroups.CreateAsync(new CreateFunctionGroupRequest
        {
            Code = "CUSTOM",
            Name = "Custom",
            SortOrder = 10,
            IsActive = true
        }, CancellationToken.None);

        var duplicate = await _functionGroups.CreateAsync(new CreateFunctionGroupRequest
        {
            Code = "CUSTOM",
            Name = "Custom 2",
            SortOrder = 11,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(duplicate.IsFailure);
        Assert.Equal(ErrorType.Conflict, duplicate.ErrorType);
    }

    [Fact]
    public async Task Delete_FunctionGroup_With_Menus_Returns_Conflict()
    {
        var result = await _functionGroups.DeleteAsync(NavigationSeedIds.GroupHome, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Delete_Menu_With_Permissions_Returns_Conflict()
    {
        var result = await _menus.DeleteAsync(NavigationSeedIds.MenuUsers, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Authorized_Navigation_Unknown_User_Returns_NotFound()
    {
        var result = await _navigation.GetAuthorizedNavigationAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.NotFound, result.ErrorType);
    }

    private async Task<Guid> CreateUserAsync(string username)
    {
        var org = await CreateOrgWithUserAsync(username);
        return org.UserId;
    }

    private async Task<OrgUser> CreateOrgWithUserAsync(string prefix)
    {
        var company = (await _companies.CreateAsync(new CreateCompanyRequest
        {
            Code = $"{prefix}C",
            Name = prefix,
            IsActive = true
        }, CancellationToken.None)).Value;

        var branch = (await _branches.CreateAsync(new CreateBranchRequest
        {
            CompanyId = company.Id,
            Code = $"{prefix}B",
            Name = "Branch",
            IsActive = true
        }, CancellationToken.None)).Value;

        var department = (await _departments.CreateAsync(new CreateDepartmentRequest
        {
            BranchId = branch.Id,
            Code = $"{prefix}D",
            Name = "Dept",
            IsActive = true
        }, CancellationToken.None)).Value;

        var position = (await _positions.CreateAsync(new CreatePositionRequest
        {
            CompanyId = company.Id,
            Code = $"{prefix}P",
            Name = "Pos",
            IsActive = true,
            DepartmentIds = [department.Id]
        }, CancellationToken.None)).Value;

        var user = (await _users.CreateAsync(new CreateUserRequest
        {
            Username = $"{prefix}user",
            FullName = "User",
            CompanyId = company.Id,
            BranchId = branch.Id,
            DepartmentId = department.Id,
            PositionId = position.Id,
            IsActive = true
        }, CancellationToken.None)).Value;

        return new OrgUser(company.Id, user.Id);
    }

    private sealed record OrgUser(Guid CompanyId, Guid UserId);
}
