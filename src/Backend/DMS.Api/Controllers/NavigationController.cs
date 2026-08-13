using DMS.Api.Extensions;
using DMS.Application.Abstractions;
using DMS.Application.Features.Navigation.AuthorizedNavigation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

/// <summary>
/// Returns the authorized left-navigation tree for the authenticated user.
/// </summary>
[ApiController]
[Authorize]
[Route("api/navigation")]
public sealed class NavigationController : ControllerBase
{
    private readonly INavigationService _navigationService;
    private readonly ICurrentUser _currentUser;

    public NavigationController(
        INavigationService navigationService,
        ICurrentUser currentUser)
    {
        _navigationService = navigationService;
        _currentUser = currentUser;
    }

    [HttpGet("authorized")]
    public async Task<ActionResult<IReadOnlyList<NavigationGroupDto>>> GetAuthorized(
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return Unauthorized(new { message = "Not authenticated." });
        }

        var result = await _navigationService.GetAuthorizedNavigationAsync(
            _currentUser.UserId.Value,
            cancellationToken);

        return result.ToActionResult();
    }
}
