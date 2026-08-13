using DMS.Api.Extensions;
using DMS.Application.Features.Authorization.Actions;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/actions")]
public sealed class ActionsController : ControllerBase
{
    private readonly IActionService _actionService;

    public ActionsController(IActionService actionService)
    {
        _actionService = actionService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ActionDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _actionService.GetAllAsync(cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ActionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _actionService.GetByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}
