using DMS.Application.Common;
using DMS.Application.Features.Authorization.PermissionEvaluation;
using DMS.Application.Features.Authorization.RolePermissions;
using DMS.Application.Features.Authorization.Roles;
using DMS.Application.Features.Authorization.UserRoles;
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

public sealed class RbacTests : IDisposable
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
    private readonly PermissionEvaluator _evaluator;

    public RbacTests()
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
        _evaluator = new PermissionEvaluator(_dbContext);
    }

    public void Dispose() => _dbContext.Dispose();

    [Fact]
    public async Task Seeded_Actions_And_Permissions_Exist()
    {
        Assert.Equal(RbacSeedIds.Actions.Count, await _dbContext.Actions.CountAsync());
        Assert.Equal(RbacSeedIds.Permissions.Count, await _dbContext.Permissions.CountAsync());
        Assert.True(await _dbContext.Permissions.AnyAsync(x => x.Code == PermissionCodes.UserView));
    }

    [Fact]
    public async Task Create_Role_Assign_Permission_With_DataScope_And_UserRole()
    {
        var org = await CreateOrgWithUserAsync();

        var role = await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = org.CompanyId,
            Code = "ADMIN",
            Name = "Administrator",
            IsActive = true
        }, CancellationToken.None);

        Assert.True(role.IsSuccess);

        var permissionId = await _dbContext.Permissions
            .Where(x => x.Code == PermissionCodes.UserView)
            .Select(x => x.Id)
            .SingleAsync();

        var assignPermission = await _rolePermissions.AssignAsync(role.Value.Id, new AssignRolePermissionRequest
        {
            PermissionId = permissionId,
            DataScope = DataScope.Company
        }, CancellationToken.None);

        Assert.True(assignPermission.IsSuccess);
        Assert.Equal(DataScope.Company, assignPermission.Value.DataScope);

        var assignRole = await _userRoles.AssignAsync(org.UserId, new AssignUserRoleRequest
        {
            RoleId = role.Value.Id
        }, CancellationToken.None);

        Assert.True(assignRole.IsSuccess);

        var effective = await _evaluator.GetEffectivePermissionsAsync(org.UserId, CancellationToken.None);
        Assert.True(effective.IsSuccess);
        Assert.Contains(effective.Value, x => x.PermissionCode == PermissionCodes.UserView && x.DataScope == DataScope.Company);

        var hasPermission = await _evaluator.HasPermissionAsync(org.UserId, PermissionCodes.UserView, CancellationToken.None);
        Assert.True(hasPermission.IsSuccess);
        Assert.True(hasPermission.Value);
    }

    [Fact]
    public async Task Duplicate_Role_Code_Within_Company_Returns_Conflict()
    {
        var company = await CreateCompanyAsync("C1");
        await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = company.Id,
            Code = "ADMIN",
            Name = "Admin",
            IsActive = true
        }, CancellationToken.None);

        var duplicate = await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = company.Id,
            Code = "ADMIN",
            Name = "Admin 2",
            IsActive = true
        }, CancellationToken.None);

        Assert.True(duplicate.IsFailure);
        Assert.Equal(ErrorType.Conflict, duplicate.ErrorType);
    }

    [Fact]
    public async Task Cannot_Assign_Role_From_Another_Company()
    {
        var orgA = await CreateOrgWithUserAsync("A");
        var companyB = await CreateCompanyAsync("CB");

        var roleB = await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = companyB.Id,
            Code = "ADMIN",
            Name = "Admin B",
            IsActive = true
        }, CancellationToken.None);

        Assert.True(roleB.IsSuccess);

        var assign = await _userRoles.AssignAsync(orgA.UserId, new AssignUserRoleRequest
        {
            RoleId = roleB.Value.Id
        }, CancellationToken.None);

        Assert.True(assign.IsFailure);
        Assert.Equal(ErrorType.Validation, assign.ErrorType);
    }

    [Fact]
    public async Task Effective_Permissions_Keep_Widest_DataScope()
    {
        var org = await CreateOrgWithUserAsync();

        var role1 = (await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = org.CompanyId,
            Code = "R1",
            Name = "Role 1",
            IsActive = true
        }, CancellationToken.None)).Value;

        var role2 = (await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = org.CompanyId,
            Code = "R2",
            Name = "Role 2",
            IsActive = true
        }, CancellationToken.None)).Value;

        var permissionId = await _dbContext.Permissions
            .Where(x => x.Code == PermissionCodes.UserView)
            .Select(x => x.Id)
            .SingleAsync();

        await _rolePermissions.AssignAsync(role1.Id, new AssignRolePermissionRequest
        {
            PermissionId = permissionId,
            DataScope = DataScope.Self
        }, CancellationToken.None);

        await _rolePermissions.AssignAsync(role2.Id, new AssignRolePermissionRequest
        {
            PermissionId = permissionId,
            DataScope = DataScope.Company
        }, CancellationToken.None);

        await _userRoles.AssignAsync(org.UserId, new AssignUserRoleRequest { RoleId = role1.Id }, CancellationToken.None);
        await _userRoles.AssignAsync(org.UserId, new AssignUserRoleRequest { RoleId = role2.Id }, CancellationToken.None);

        var effective = await _evaluator.GetEffectivePermissionsAsync(org.UserId, CancellationToken.None);
        Assert.True(effective.IsSuccess);

        var userView = Assert.Single(effective.Value, x => x.PermissionCode == PermissionCodes.UserView);
        Assert.Equal(DataScope.Company, userView.DataScope);
    }

    [Fact]
    public async Task Delete_Role_With_Assignments_Returns_Conflict()
    {
        var org = await CreateOrgWithUserAsync();
        var role = (await _roles.CreateAsync(new CreateRoleRequest
        {
            CompanyId = org.CompanyId,
            Code = "ADMIN",
            Name = "Admin",
            IsActive = true
        }, CancellationToken.None)).Value;

        await _userRoles.AssignAsync(org.UserId, new AssignUserRoleRequest { RoleId = role.Id }, CancellationToken.None);

        var delete = await _roles.DeleteAsync(role.Id, CancellationToken.None);
        Assert.True(delete.IsFailure);
        Assert.Equal(ErrorType.Conflict, delete.ErrorType);
    }

    [Fact]
    public void DataScopeRules_All_Is_Wider_Than_Self()
    {
        Assert.True(DataScopeRules.IsWider(DataScope.All, DataScope.Self));
        Assert.False(DataScopeRules.IsWider(DataScope.Self, DataScope.Company));
    }

    private async Task<CompanyDto> CreateCompanyAsync(string code)
    {
        var result = await _companies.CreateAsync(new CreateCompanyRequest
        {
            Code = code,
            Name = code,
            IsActive = true
        }, CancellationToken.None);
        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private async Task<OrgUser> CreateOrgWithUserAsync(string prefix = "X")
    {
        var company = await CreateCompanyAsync($"{prefix}C");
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
