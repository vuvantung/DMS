using DMS.Api.Extensions;
using DMS.Application.Features.Navigation.FunctionGroups;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/function-groups")]
public sealed class FunctionGroupsController : ControllerBase
{
    private readonly IFunctionGroupService _functionGroupService;
    private readonly IValidator<CreateFunctionGroupRequest> _createValidator;
    private readonly IValidator<UpdateFunctionGroupRequest> _updateValidator;

    public FunctionGroupsController(
        IFunctionGroupService functionGroupService,
        IValidator<CreateFunctionGroupRequest> createValidator,
        IValidator<UpdateFunctionGroupRequest> updateValidator)
    {
        _functionGroupService = functionGroupService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FunctionGroupDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await _functionGroupService.GetAllAsync(cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FunctionGroupDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _functionGroupService.GetByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<FunctionGroupDto>> Create(
        [FromBody] CreateFunctionGroupRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _functionGroupService.CreateAsync(request, cancellationToken);
        return result.ToCreatedResult(nameof(GetById), new { id = result.IsSuccess ? result.Value.Id : Guid.Empty });
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<FunctionGroupDto>> Update(
        Guid id,
        [FromBody] UpdateFunctionGroupRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _functionGroupService.UpdateAsync(id, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _functionGroupService.DeleteAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}
