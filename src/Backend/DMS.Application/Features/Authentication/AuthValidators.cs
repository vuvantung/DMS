using FluentValidation;
using Microsoft.Extensions.Options;
using DMS.Application.Common;

namespace DMS.Application.Features.Authentication;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(200);
    }
}

public sealed class SetPasswordRequest
{
    public string Password { get; init; } = string.Empty;
}

public sealed class SetPasswordRequestValidator : AbstractValidator<SetPasswordRequest>
{
    public SetPasswordRequestValidator(IOptions<AuthenticationOptions> options)
    {
        var minLength = Math.Max(8, options.Value.MinimumPasswordLength);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(minLength)
            .MaximumLength(200);
    }
}
