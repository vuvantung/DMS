using DMS.Shared.Results;

namespace DMS.Application.Features.Navigation.AuthorizedNavigation;

public interface INavigationService
{
    Task<Result<IReadOnlyList<NavigationGroupDto>>> GetAuthorizedNavigationAsync(
        Guid userId,
        CancellationToken cancellationToken);
}
