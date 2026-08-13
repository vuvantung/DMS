using DMS.Application.Abstractions;
using DMS.Shared.Results;

namespace DMS.Application.Common;

public static class CompanyAccessFilter
{
    /// <summary>
    /// Resolves the company filter for list queries.
    /// When the actor is company-constrained, client-supplied companyId is ignored/forced.
    /// </summary>
    public static async Task<Result<Guid?>> ResolveListCompanyFilterAsync(
        ICompanyAccessScope companyAccessScope,
        Guid? requestedCompanyId,
        CancellationToken cancellationToken)
    {
        var constrained = await companyAccessScope.GetConstrainedCompanyIdAsync(cancellationToken);
        if (constrained.IsFailure)
        {
            return Result.Failure<Guid?>(constrained.Error!, constrained.ErrorType);
        }

        if (constrained.Value.HasValue)
        {
            if (requestedCompanyId.HasValue && requestedCompanyId.Value != constrained.Value.Value)
            {
                return Result.Failure<Guid?>(
                    "Access to this company is not allowed.",
                    ErrorType.Forbidden);
            }

            return Result.Success<Guid?>(constrained.Value.Value);
        }

        return Result.Success(requestedCompanyId);
    }
}
