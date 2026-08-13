using DMS.Api.Extensions;
using DMS.Application.Features.Authorization.RolePermissions;
using DMS.Domain.Constants;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/roles/{roleId:guid}/permissions")]
public sealed class RolePermissionsController : ControllerBase
{
    private readonly IRolePermissionService _rolePermissionService;

    public RolePermissionsController(IRolePermissionService rolePermissionService)
    {
        _rolePermissionService = rolePermissionService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RolePermissionDto>>> GetByRole(
        Guid roleId,
        CancellationToken cancellationToken)
    {
        var result = await _rolePermissionService.GetByRoleIdAsync(roleId, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<RolePermissionDto>> Assign(
        Guid roleId,
        [FromBody] AssignRolePermissionRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(DataScope), request.DataScope))
        {
            return BadRequest(new { message = "Invalid data scope." });
        }

        var result = await _rolePermissionService.AssignAsync(roleId, request, cancellationToken);
        if (result.IsFailure)
        {
            return result.ToActionResult();
        }

        return CreatedAtAction(
            nameof(GetByRole),
            new { roleId },
            result.Value);
    }

    [HttpPut("{rolePermissionId:guid}")]
    public async Task<ActionResult<RolePermissionDto>> UpdateScope(
        Guid roleId,
        Guid rolePermissionId,
        [FromBody] UpdateRolePermissionScopeRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(typeof(DataScope), request.DataScope))
        {
            return BadRequest(new { message = "Invalid data scope." });
        }

        var result = await _rolePermissionService.UpdateScopeAsync(rolePermissionId, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{rolePermissionId:guid}")]
    public async Task<ActionResult> Remove(
        Guid roleId,
        Guid rolePermissionId,
        CancellationToken cancellationToken)
    {
        var result = await _rolePermissionService.RemoveAsync(rolePermissionId, cancellationToken);
        return result.ToActionResult();
    }
}
