using DMS.Api.Extensions;
using DMS.Application.Features.Profile;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public sealed class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;
    private readonly IValidator<UpdateMyProfileRequest> _profileValidator;
    private readonly IValidator<UpdateMyAvatarRequest> _avatarValidator;
    private readonly IValidator<ChangeMyPasswordRequest> _passwordValidator;

    public ProfileController(
        IProfileService profileService,
        IValidator<UpdateMyProfileRequest> profileValidator,
        IValidator<UpdateMyAvatarRequest> avatarValidator,
        IValidator<ChangeMyPasswordRequest> passwordValidator)
    {
        _profileService = profileService;
        _profileValidator = profileValidator;
        _avatarValidator = avatarValidator;
        _passwordValidator = passwordValidator;
    }

    [HttpGet]
    public async Task<ActionResult<MyProfileDto>> Get(CancellationToken cancellationToken)
    {
        var result = await _profileService.GetMyProfileAsync(cancellationToken);
        return result.ToActionResult();
    }

    [HttpPut]
    public async Task<ActionResult<MyProfileDto>> Update(
        [FromBody] UpdateMyProfileRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _profileValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _profileService.UpdateMyProfileAsync(request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPut("avatar")]
    public async Task<ActionResult<MyProfileDto>> UpdateAvatar(
        [FromBody] UpdateMyAvatarRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _avatarValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _profileService.UpdateMyAvatarAsync(request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPut("password")]
    public async Task<ActionResult> ChangePassword(
        [FromBody] ChangeMyPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _passwordValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return BadRequest(new { message = validation.Errors[0].ErrorMessage });
        }

        var result = await _profileService.ChangeMyPasswordAsync(request, cancellationToken);
        return result.ToActionResult();
    }
}
