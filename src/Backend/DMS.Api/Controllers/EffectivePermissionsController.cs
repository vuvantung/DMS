using DMS.Api.Extensions;
using DMS.Application.Abstractions;
using DMS.Application.Features.Authorization.PermissionEvaluation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/auth/effective-permissions")]
public sealed class EffectivePermissionsController : ControllerBase
{
    private readonly IPermissionEvaluator _permissionEvaluator;
    private readonly ICurrentUser _currentUser;

    public EffectivePermissionsController(
        IPermissionEvaluator permissionEvaluator,
        ICurrentUser currentUser)
    {
        _permissionEvaluator = permissionEvaluator;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EffectivePermissionDto>>> GetEffectivePermissions(
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
        {
            return Unauthorized(new { message = "Not authenticated." });
        }

        var result = await _permissionEvaluator.GetEffectivePermissionsAsync(
            _currentUser.UserId.Value,
            cancellationToken);

        return result.ToActionResult();
    }
}
