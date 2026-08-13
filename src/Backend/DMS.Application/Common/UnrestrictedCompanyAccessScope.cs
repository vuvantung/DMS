using DMS.Application.Abstractions;
using DMS.Shared.Results;

namespace DMS.Application.Common;

/// <summary>
/// Test / unrestricted helper: never constrains company access.
/// </summary>
public sealed class UnrestrictedCompanyAccessScope : ICompanyAccessScope
{
    public Task<Result<Guid?>> GetConstrainedCompanyIdAsync(CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success<Guid?>(null));

    public Task<Result> EnsureCompanyAccessAsync(Guid companyId, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());
}
