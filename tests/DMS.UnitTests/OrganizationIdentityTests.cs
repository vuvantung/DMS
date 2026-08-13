using DMS.Application.Common;
using DMS.Application.Features.Organization.Branches;
using DMS.Application.Features.Organization.Companies;
using DMS.Application.Features.Organization.Departments;
using DMS.Application.Features.Organization.Positions;
using DMS.Application.Features.Users;
using DMS.Persistence.DbContexts;
using DMS.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace DMS.UnitTests;

public sealed class OrganizationIdentityTests : IDisposable
{
    private readonly DmsDbContext _dbContext;
    private readonly CompanyService _companies;
    private readonly BranchService _branches;
    private readonly DepartmentService _departments;
    private readonly PositionService _positions;
    private readonly UserService _users;

    public OrganizationIdentityTests()
    {
        var options = new DbContextOptionsBuilder<DmsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new DmsDbContext(options);
        _companies = new CompanyService(_dbContext, new UnrestrictedCompanyAccessScope());
        _branches = new BranchService(_dbContext, new UnrestrictedCompanyAccessScope());
        _departments = new DepartmentService(_dbContext, new UnrestrictedCompanyAccessScope());
        _positions = new PositionService(_dbContext, new UnrestrictedCompanyAccessScope());
        _users = TestServiceFactory.CreateUserService(_dbContext);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }

    [Fact]
    public async Task Create_Company_Branch_Department_Position_User_Succeeds()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        var department = await CreateDepartmentAsync(branch.Id, "D01", "Department 1");
        var position = await CreatePositionAsync(company.Id, departmentIds: [department.Id], code: "P01", name: "Position 1");

        var userResult = await _users.CreateAsync(new CreateUserRequest
        {
            Username = "jdoe",
            Email = "jdoe@example.com",
            FullName = "John Doe",
            PhoneNumber = "0123456789",
            CompanyId = company.Id,
            BranchId = branch.Id,
            DepartmentId = department.Id,
            PositionId = position.Id,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(userResult.IsSuccess);
        Assert.Equal("jdoe", userResult.Value.Username);
        Assert.Equal(company.Id, userResult.Value.CompanyId);
    }

    [Fact]
    public async Task Duplicate_Company_Code_Returns_Conflict()
    {
        await CreateCompanyAsync("C01", "Company 1");

        var result = await _companies.CreateAsync(new CreateCompanyRequest
        {
            Code = "C01",
            Name = "Company 2",
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Duplicate_Branch_Code_Within_Company_Returns_Conflict()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        await CreateBranchAsync(company.Id, "B01", "Branch 1");

        var result = await _branches.CreateAsync(new CreateBranchRequest
        {
            CompanyId = company.Id,
            Code = "B01",
            Name = "Branch 2",
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Duplicate_Department_Code_Within_Branch_Returns_Conflict()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        await CreateDepartmentAsync(branch.Id, "D01", "Dept 1");

        var result = await _departments.CreateAsync(new CreateDepartmentRequest
        {
            BranchId = branch.Id,
            Code = "D01",
            Name = "Dept 2",
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Duplicate_Position_Code_Within_Company_Returns_Conflict()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        var department = await CreateDepartmentAsync(branch.Id, "D01", "Dept 1");
        await CreatePositionAsync(company.Id, departmentIds: [department.Id], code: "P01", name: "Pos 1");

        var result = await _positions.CreateAsync(new CreatePositionRequest
        {
            CompanyId = company.Id,
            Code = "P01",
            Name = "Pos 2",
            IsActive = true,
            DepartmentIds = [department.Id]
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Duplicate_Username_Returns_Conflict()
    {
        var org = await CreateFullOrgAsync();
        await CreateUserAsync(org, "jdoe", "a@example.com");

        var result = await _users.CreateAsync(new CreateUserRequest
        {
            Username = "jdoe",
            Email = "b@example.com",
            FullName = "Jane",
            CompanyId = org.CompanyId,
            BranchId = org.BranchId,
            DepartmentId = org.DepartmentId,
            PositionId = org.PositionId,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Duplicate_Email_Returns_Conflict()
    {
        var org = await CreateFullOrgAsync();
        await CreateUserAsync(org, "user1", "same@example.com");

        var result = await _users.CreateAsync(new CreateUserRequest
        {
            Username = "user2",
            Email = "same@example.com",
            FullName = "User 2",
            CompanyId = org.CompanyId,
            BranchId = org.BranchId,
            DepartmentId = org.DepartmentId,
            PositionId = org.PositionId,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Invalid_Branch_Company_Relationship_Fails()
    {
        var companyA = await CreateCompanyAsync("CA", "Company A");
        var companyB = await CreateCompanyAsync("CB", "Company B");

        var result = await _branches.CreateAsync(new CreateBranchRequest
        {
            CompanyId = Guid.NewGuid(),
            Code = "B01",
            Name = "Orphan",
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsFailure);

        var branchOnB = await CreateBranchAsync(companyB.Id, "B01", "Branch B");
        var dept = await CreateDepartmentAsync(branchOnB.Id, "D01", "Dept");
        var pos = await CreatePositionAsync(companyB.Id, departmentIds: [dept.Id], code: "P01", name: "Pos");

        var userResult = await _users.CreateAsync(new CreateUserRequest
        {
            Username = "baduser",
            FullName = "Bad User",
            CompanyId = companyA.Id,
            BranchId = branchOnB.Id,
            DepartmentId = dept.Id,
            PositionId = pos.Id,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(userResult.IsFailure);
        Assert.Equal(ErrorType.Validation, userResult.ErrorType);
    }

    [Fact]
    public async Task Invalid_Department_Branch_And_Position_Mapping_Fails_For_User()
    {
        var orgA = await CreateFullOrgAsync("A");
        var orgB = await CreateFullOrgAsync("B");

        var wrongDepartment = await _users.CreateAsync(new CreateUserRequest
        {
            Username = "wrongdept",
            FullName = "Wrong Dept",
            CompanyId = orgA.CompanyId,
            BranchId = orgA.BranchId,
            DepartmentId = orgB.DepartmentId,
            PositionId = orgA.PositionId,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(wrongDepartment.IsFailure);

        var wrongPosition = await _users.CreateAsync(new CreateUserRequest
        {
            Username = "wrongpos",
            FullName = "Wrong Pos",
            CompanyId = orgA.CompanyId,
            BranchId = orgA.BranchId,
            DepartmentId = orgA.DepartmentId,
            PositionId = orgB.PositionId,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(wrongPosition.IsFailure);
    }

    [Fact]
    public async Task Branch_Mapped_Position_Does_Not_Appear_For_Department_User()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        var department = await CreateDepartmentAsync(branch.Id, "D01", "Dept 1");
        var position = await CreatePositionAsync(
            company.Id,
            branchIds: [branch.Id],
            code: "P01",
            name: "Branch Pos");

        var result = await _users.CreateAsync(new CreateUserRequest
        {
            Username = "deptuser",
            FullName = "Dept User",
            CompanyId = company.Id,
            BranchId = branch.Id,
            DepartmentId = department.Id,
            PositionId = position.Id,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.ErrorType);
    }

    [Fact]
    public async Task Unmapped_Position_Is_Hidden_For_Assignment()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        await CreatePositionAsync(company.Id, code: "P01", name: "Hidden");

        var list = await _positions.GetAllAsync(
            company.Id,
            branch.Id,
            departmentId: null,
            forAssignment: true,
            CancellationToken.None);

        Assert.True(list.IsSuccess);
        Assert.Empty(list.Value);
    }

    [Fact]
    public async Task Delete_Company_With_Branches_Returns_Conflict()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        await CreateBranchAsync(company.Id, "B01", "Branch 1");

        var result = await _companies.DeleteAsync(company.Id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Delete_Branch_With_Departments_Returns_Conflict()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        await CreateDepartmentAsync(branch.Id, "D01", "Dept");

        var result = await _branches.DeleteAsync(branch.Id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Delete_Department_With_Position_Mappings_Returns_Conflict()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        var department = await CreateDepartmentAsync(branch.Id, "D01", "Dept");
        await CreatePositionAsync(company.Id, departmentIds: [department.Id], code: "P01", name: "Pos");

        var result = await _departments.DeleteAsync(department.Id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Delete_Position_With_Users_Returns_Conflict()
    {
        var org = await CreateFullOrgAsync();
        await CreateUserAsync(org, "jdoe", null);

        var result = await _positions.DeleteAsync(org.PositionId, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.ErrorType);
    }

    [Fact]
    public async Task Create_Branch_Department_Position_Auto_Increments_SortOrder()
    {
        var company = await CreateCompanyAsync("C01", "Company 1");
        var branch1 = await CreateBranchAsync(company.Id, "B01", "Branch 1");
        var branch2 = await CreateBranchAsync(company.Id, "B02", "Branch 2");

        Assert.Equal(1, branch1.SortOrder);
        Assert.Equal(2, branch2.SortOrder);

        var dept1 = await CreateDepartmentAsync(branch1.Id, "D01", "Dept 1");
        var dept2 = await CreateDepartmentAsync(branch1.Id, "D02", "Dept 2");
        Assert.Equal(1, dept1.SortOrder);
        Assert.Equal(2, dept2.SortOrder);

        var pos1 = await CreatePositionAsync(company.Id, departmentIds: [dept1.Id], code: "P01", name: "Pos 1");
        var pos2 = await CreatePositionAsync(company.Id, departmentIds: [dept1.Id], code: "P02", name: "Pos 2");
        Assert.Equal(1, pos1.SortOrder);
        Assert.Equal(2, pos2.SortOrder);
    }

    private async Task<CompanyDto> CreateCompanyAsync(string code, string name)
    {
        var result = await _companies.CreateAsync(new CreateCompanyRequest
        {
            Code = code,
            Name = name,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private async Task<BranchDto> CreateBranchAsync(Guid companyId, string code, string name)
    {
        var result = await _branches.CreateAsync(new CreateBranchRequest
        {
            CompanyId = companyId,
            Code = code,
            Name = name,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private async Task<DepartmentDto> CreateDepartmentAsync(Guid branchId, string code, string name)
    {
        var result = await _departments.CreateAsync(new CreateDepartmentRequest
        {
            BranchId = branchId,
            Code = code,
            Name = name,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private async Task<PositionDto> CreatePositionAsync(
        Guid companyId,
        string code,
        string name,
        IReadOnlyList<Guid>? branchIds = null,
        IReadOnlyList<Guid>? departmentIds = null)
    {
        var result = await _positions.CreateAsync(new CreatePositionRequest
        {
            CompanyId = companyId,
            Code = code,
            Name = name,
            IsActive = true,
            BranchIds = branchIds ?? Array.Empty<Guid>(),
            DepartmentIds = departmentIds ?? Array.Empty<Guid>()
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
        return result.Value;
    }

    private async Task<OrgIds> CreateFullOrgAsync(string prefix = "X")
    {
        var company = await CreateCompanyAsync($"{prefix}C", $"{prefix} Company");
        var branch = await CreateBranchAsync(company.Id, $"{prefix}B", $"{prefix} Branch");
        var department = await CreateDepartmentAsync(branch.Id, $"{prefix}D", $"{prefix} Dept");
        var position = await CreatePositionAsync(
            company.Id,
            departmentIds: [department.Id],
            code: $"{prefix}P",
            name: $"{prefix} Pos");

        return new OrgIds(company.Id, branch.Id, department.Id, position.Id);
    }

    private async Task CreateUserAsync(OrgIds org, string username, string? email)
    {
        var result = await _users.CreateAsync(new CreateUserRequest
        {
            Username = username,
            Email = email,
            FullName = username,
            CompanyId = org.CompanyId,
            BranchId = org.BranchId,
            DepartmentId = org.DepartmentId,
            PositionId = org.PositionId,
            IsActive = true
        }, CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    private sealed record OrgIds(Guid CompanyId, Guid BranchId, Guid DepartmentId, Guid PositionId);
}
