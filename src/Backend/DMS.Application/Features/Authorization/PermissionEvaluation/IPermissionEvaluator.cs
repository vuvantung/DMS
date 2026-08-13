using DMS.Domain.Constants;
using DMS.Shared.Results;

namespace DMS.Application.Features.Authorization.PermissionEvaluation;

public sealed class EffectivePermissionDto
{
    public string PermissionCode { get; init; } = string.Empty;

    public DataScope DataScope { get; init; }
}

public interface IPermissionEvaluator
{
    Task<Result<IReadOnlyList<EffectivePermissionDto>>> GetEffectivePermissionsAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<Result<bool>> HasPermissionAsync(
        Guid userId,
        string permissionCode,
        CancellationToken cancellationToken);
}
