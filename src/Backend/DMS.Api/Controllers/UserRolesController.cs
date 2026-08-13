using DMS.Api.Extensions;
using DMS.Application.Features.Authorization.UserRoles;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/users/{userId:guid}/roles")]
public sealed class UserRolesController : ControllerBase
{
    private readonly IUserRoleService _userRoleService;

    public UserRolesController(IUserRoleService userRoleService)
    {
        _userRoleService = userRoleService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserRoleDto>>> GetByUser(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var result = await _userRoleService.GetByUserIdAsync(userId, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<UserRoleDto>> Assign(
        Guid userId,
        [FromBody] AssignUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        if (request.RoleId == Guid.Empty)
        {
            return BadRequest(new { message = "RoleId is required." });
        }

        var result = await _userRoleService.AssignAsync(userId, request, cancellationToken);
        if (result.IsFailure)
        {
            return result.ToActionResult();
        }

        return CreatedAtAction(
            nameof(GetByUser),
            new { userId },
            result.Value);
    }

    [HttpDelete("{userRoleId:guid}")]
    public async Task<ActionResult> Remove(
        Guid userId,
        Guid userRoleId,
        CancellationToken cancellationToken)
    {
        var result = await _userRoleService.RemoveAsync(userRoleId, cancellationToken);
        return result.ToActionResult();
    }
}
