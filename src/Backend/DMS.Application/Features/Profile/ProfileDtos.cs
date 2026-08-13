using FluentValidation;
using Microsoft.Extensions.Options;
using DMS.Application.Common;

namespace DMS.Application.Features.Profile;

public sealed class MyProfileDto
{
    public Guid Id { get; init; }

    public string Username { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string FullName { get; init; } = string.Empty;

    public string? PhoneNumber { get; init; }

    public string? Address { get; init; }

    public string? CitizenId { get; init; }

    public string? AvatarUrl { get; init; }

    public Guid CompanyId { get; init; }

    public string? CompanyName { get; init; }

    public Guid BranchId { get; init; }

    public string? BranchName { get; init; }

    public Guid? DepartmentId { get; init; }

    public string? DepartmentName { get; init; }

    public Guid PositionId { get; init; }

    public string? PositionName { get; init; }
}

public sealed class UpdateMyProfileRequest
{
    public string FullName { get; init; } = string.Empty;

    public string? Email { get; init; }

    public string? PhoneNumber { get; init; }

    public string? Address { get; init; }

    public string? CitizenId { get; init; }
}

public sealed class UpdateMyAvatarRequest
{
    /// <summary>
    /// Data URL (image/*;base64,...) or absolute/relative URL. Null clears the avatar.
    /// </summary>
    public string? AvatarUrl { get; init; }
}

public sealed class ChangeMyPasswordRequest
{
    public string CurrentPassword { get; init; } = string.Empty;

    public string NewPassword { get; init; } = string.Empty;
}

public sealed class UpdateMyProfileRequestValidator : AbstractValidator<UpdateMyProfileRequest>
{
    public UpdateMyProfileRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Email)
            .EmailAddress()
            .MaximumLength(256)
            .When(x => !string.IsNullOrWhiteSpace(x.Email));

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(30)
            .When(x => x.PhoneNumber is not null);

        RuleFor(x => x.Address)
            .MaximumLength(500)
            .When(x => x.Address is not null);

        RuleFor(x => x.CitizenId)
            .MaximumLength(20)
            .Matches(@"^[0-9]*$")
            .When(x => !string.IsNullOrWhiteSpace(x.CitizenId))
            .WithMessage("Citizen ID must contain digits only.");
    }
}

public sealed class UpdateMyAvatarRequestValidator : AbstractValidator<UpdateMyAvatarRequest>
{
    public const int MaxAvatarLength = 300_000;

    public UpdateMyAvatarRequestValidator()
    {
        RuleFor(x => x.AvatarUrl)
            .MaximumLength(MaxAvatarLength)
            .When(x => x.AvatarUrl is not null);
    }
}

public sealed class ChangeMyPasswordRequestValidator : AbstractValidator<ChangeMyPasswordRequest>
{
    public ChangeMyPasswordRequestValidator(IOptions<AuthenticationOptions> options)
    {
        var minLength = Math.Max(8, options.Value.MinimumPasswordLength);

        RuleFor(x => x.CurrentPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(minLength)
            .MaximumLength(200)
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("New password must be different from the current password.");
    }
}
