using DMS.Api.Extensions;
using DMS.Application.Features.Navigation.MenuPermissions;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/menus/{menuId:guid}/permissions")]
public sealed class MenuPermissionsController : ControllerBase
{
    private readonly IMenuPermissionService _menuPermissionService;

    public MenuPermissionsController(IMenuPermissionService menuPermissionService)
    {
        _menuPermissionService = menuPermissionService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MenuPermissionDto>>> GetByMenu(
        Guid menuId,
        CancellationToken cancellationToken)
    {
        var result = await _menuPermissionService.GetByMenuIdAsync(menuId, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<MenuPermissionDto>> Assign(
        Guid menuId,
        [FromBody] AssignMenuPermissionRequest request,
        CancellationToken cancellationToken)
    {
        if (request.PermissionId == Guid.Empty)
        {
            return BadRequest(new { message = "PermissionId is required." });
        }

        var result = await _menuPermissionService.AssignAsync(menuId, request, cancellationToken);
        if (result.IsFailure)
        {
            return result.ToActionResult();
        }

        return CreatedAtAction(nameof(GetByMenu), new { menuId }, result.Value);
    }

    [HttpDelete("{menuPermissionId:guid}")]
    public async Task<ActionResult> Remove(
        Guid menuId,
        Guid menuPermissionId,
        CancellationToken cancellationToken)
    {
        var result = await _menuPermissionService.RemoveAsync(menuPermissionId, cancellationToken);
        return result.ToActionResult();
    }
}
