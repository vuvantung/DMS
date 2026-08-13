using DMS.Api.Extensions;
using DMS.Application.Features.Navigation.Menus;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/menus")]
public sealed class MenusController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly IValidator<CreateMenuRequest> _createValidator;
    private readonly IValidator<UpdateMenuRequest> _updateValidator;

    public MenusController(
        IMenuService menuService,
        IValidator<CreateMenuRequest> createValidator,
        IValidator<UpdateMenuRequest> updateValidator)
    {
        _menuService = menuService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MenuDto>>> GetAll(
        [FromQuery] Guid? functionGroupId,
        CancellationToken cancellationToken)
    {
        var result = await _menuService.GetAllAsync(functionGroupId, cancellationToken);
        return result.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MenuDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _menuService.GetByIdAsync(id, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult<MenuDto>> Create(
        [FromBody] CreateMenuRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _menuService.CreateAsync(request, cancellationToken);
        return result.ToCreatedResult(nameof(GetById), new { id = result.IsSuccess ? result.Value.Id : Guid.Empty });
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MenuDto>> Update(
        Guid id,
        [FromBody] UpdateMenuRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _menuService.UpdateAsync(id, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _menuService.DeleteAsync(id, cancellationToken);
        return result.ToActionResult();
    }
}
