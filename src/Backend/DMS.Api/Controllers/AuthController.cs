using DMS.Application.Features.Authentication;
using DMS.Api.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IAntiforgery _antiforgery;

    public AuthController(
        IAuthenticationService authenticationService,
        IValidator<LoginRequest> loginValidator,
        IAntiforgery antiforgery)
    {
        _authenticationService = authenticationService;
        _loginValidator = loginValidator;
        _antiforgery = antiforgery;
    }

    [AllowAnonymous]
    [HttpGet("csrf")]
    public IActionResult GetCsrfToken()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _loginValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        var result = await _authenticationService.LoginAsync(
            request,
            ip,
            userAgent,
            cancellationToken);

        return result.ToActionResult();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult> Logout(CancellationToken cancellationToken)
    {
        var result = await _authenticationService.LogoutAsync(cancellationToken);
        return result.ToActionResult();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<CurrentUserDto>> Me(CancellationToken cancellationToken)
    {
        var result = await _authenticationService.GetCurrentUserAsync(cancellationToken);
        if (result.IsFailure && result.ErrorType == DMS.Shared.Results.ErrorType.Validation)
        {
            return Unauthorized(new { message = result.Error });
        }

        return result.ToActionResult();
    }
}
