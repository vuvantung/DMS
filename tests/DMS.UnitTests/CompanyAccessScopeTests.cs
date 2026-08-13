using DMS.Application.Common;
using DMS.Shared.Results;

namespace DMS.UnitTests;

public sealed class CompanyAccessScopeTests
{
    [Fact]
    public async Task SystemAdmin_Is_Unrestricted()
    {
        var currentUser = new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = Guid.NewGuid(),
            CompanyId = Guid.NewGuid(),
            IsSystemAdmin = true
        };

        var scope = new CompanyAccessScope(currentUser);
        var result = await scope.GetConstrainedCompanyIdAsync(CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task CompanyAdmin_Is_Constrained_To_Home_Company()
    {
        var companyId = Guid.NewGuid();
        var currentUser = new FakeCurrentUser
        {
            IsAuthenticated = true,
            UserId = Guid.NewGuid(),
            CompanyId = companyId,
            IsSystemAdmin = false
        };

        var scope = new CompanyAccessScope(currentUser);
        var result = await scope.GetConstrainedCompanyIdAsync(CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(companyId, result.Value);

        var denied = await scope.EnsureCompanyAccessAsync(Guid.NewGuid(), CancellationToken.None);
        Assert.True(denied.IsFailure);
        Assert.Equal(ErrorType.Forbidden, denied.ErrorType);

        var allowed = await scope.EnsureCompanyAccessAsync(companyId, CancellationToken.None);
        Assert.True(allowed.IsSuccess);
    }
}
