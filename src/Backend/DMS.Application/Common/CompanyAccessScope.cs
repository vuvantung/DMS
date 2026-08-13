using DMS.Application.Abstractions;
using DMS.Shared.Results;

namespace DMS.Application.Common;

public sealed class CompanyAccessScope : ICompanyAccessScope
{
    private readonly ICurrentUser _currentUser;

    public CompanyAccessScope(ICurrentUser currentUser)
    {
        _currentUser = currentUser;
    }

    public Task<Result<Guid?>> GetConstrainedCompanyIdAsync(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.UserId.HasValue)
        {
            return Task.FromResult(
                Result.Failure<Guid?>("Not authenticated.", ErrorType.Unauthorized));
        }

        if (_currentUser.IsSystemAdmin)
        {
            return Task.FromResult(Result.Success<Guid?>(null));
        }

        if (!_currentUser.CompanyId.HasValue)
        {
            return Task.FromResult(
                Result.Failure<Guid?>("Current user has no company.", ErrorType.Validation));
        }

        return Task.FromResult(Result.Success<Guid?>(_currentUser.CompanyId.Value));
    }

    public async Task<Result> EnsureCompanyAccessAsync(Guid companyId, CancellationToken cancellationToken)
    {
        var constrained = await GetConstrainedCompanyIdAsync(cancellationToken);
        if (constrained.IsFailure)
        {
            return Result.Failure(constrained.Error!, constrained.ErrorType);
        }

        if (constrained.Value.HasValue && constrained.Value.Value != companyId)
        {
            return Result.Failure(
                "Access to this company is not allowed.",
                ErrorType.Forbidden);
        }

        return Result.Success();
    }
}
