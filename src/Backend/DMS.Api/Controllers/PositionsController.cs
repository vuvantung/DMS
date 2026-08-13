using DMS.Api.Extensions;
using DMS.Application.Features.Organization.Positions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/positions")]
public sealed class PositionsController : ControllerBase
{
    private readonly IPositionService _positionService;
    private readonly IValidator<CreatePositionRequest> _createValidator;
    private readonly IValidator<UpdatePositionRequest> _updateValidator;

    public PositionsController(
        IPositionService positionService,
        IValidator<CreatePositionRequest> createValidator,
        IValidator<UpdatePositionRequest> updateValidator)
    {
        _positionService = positionService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PositionDto>>> GetAll(
        [FromQuery] Guid? companyId,
        [FromQuery] Guid? branchId,
        [FromQuery] Guid? departmentId,
        [FromQuery] bool forAssignment = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _positionService.GetAllAsync(
            companyId,
            branchId,
            departmentId,
            forAssignment,
            cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PositionDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _positionService.GetByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<PositionDto>> Create(
        [FromBody] CreatePositionRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _positionService.CreateAsync(request, cancellationToken);
        return result.ToCreatedResult(nameof(GetById), new { id = result.IsSuccess ? result.Value.Id : Guid.Empty });
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PositionDto>> Update(
        Guid id,
        [FromBody] UpdatePositionRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _positionService.UpdateAsync(id, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _positionService.DeleteAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}
