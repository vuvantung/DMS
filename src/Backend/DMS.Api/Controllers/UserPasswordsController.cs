using DMS.Api.Extensions;
using DMS.Application.Features.Authentication;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users/{userId:guid}/password")]
public sealed class UserPasswordsController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IValidator<SetPasswordRequest> _validator;

    public UserPasswordsController(
        IAuthenticationService authenticationService,
        IValidator<SetPasswordRequest> validator)
    {
        _authenticationService = authenticationService;
        _validator = validator;
    }

    [HttpPut]
    public async Task<ActionResult> SetPassword(
        Guid userId,
        [FromBody] SetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _authenticationService.SetPasswordAsync(
            userId,
            request.Password,
            cancellationToken);

        return result.ToActionResult();
    }
}
