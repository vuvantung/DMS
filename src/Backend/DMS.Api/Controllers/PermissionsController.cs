using DMS.Api.Extensions;
using DMS.Application.Features.Authorization.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/permissions")]
public sealed class PermissionsController : ControllerBase
{
    private readonly IPermissionService _permissionService;

    public PermissionsController(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PermissionDto>>> GetAll(
        [FromQuery] string? module,
        CancellationToken cancellationToken)
    {
        var result = await _permissionService.GetAllAsync(module, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PermissionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _permissionService.GetByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}
