using DMS.Shared.Results;

namespace DMS.Application.Abstractions;

/// <summary>
/// Resolves whether the current actor can access all companies or only their home company.
/// System-wide access requires <see cref="ICurrentUser.IsSystemAdmin"/>.
/// </summary>
public interface ICompanyAccessScope
{
    /// <summary>
    /// Null means unrestricted (all companies). Otherwise the only allowed CompanyId.
    /// </summary>
    Task<Result<Guid?>> GetConstrainedCompanyIdAsync(CancellationToken cancellationToken);

    Task<Result> EnsureCompanyAccessAsync(Guid companyId, CancellationToken cancellationToken);
}
