using DMS.Application.Abstractions;
using DMS.Shared.Results;

namespace DMS.Application.Common;

/// <summary>
/// Shared navigation catalogs (Function Groups, Menus) are global — not per company.
/// Only system administrators may mutate or manage them.
/// </summary>
public static class SystemCatalogAccess
{
    public static Result EnsureSystemAdmin(ICurrentUser currentUser)
    {
        if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
        {
            return Result.Failure("Not authenticated.", ErrorType.Unauthorized);
        }

        if (!currentUser.IsSystemAdmin)
        {
            return Result.Failure(
                "Only system administrators can manage the shared navigation catalog.",
                ErrorType.Forbidden);
        }

        return Result.Success();
    }
}
