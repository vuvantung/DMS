using DMS.Application.Common;
using FluentValidation;

namespace DMS.Application.Features.Navigation.Menus;

public sealed class CreateMenuRequestValidator : AbstractValidator<CreateMenuRequest>
{
    public CreateMenuRequestValidator()
    {
        RuleFor(x => x.FunctionGroupId)
            .NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(CodeRules.Pattern)
            .WithMessage(CodeRules.Message);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Path)
            .MaximumLength(500)
            .When(x => x.Path is not null);

        RuleFor(x => x.Icon)
            .MaximumLength(100)
            .When(x => x.Icon is not null);
    }
}

public sealed class UpdateMenuRequestValidator : AbstractValidator<UpdateMenuRequest>
{
    public UpdateMenuRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(CodeRules.Pattern)
            .WithMessage(CodeRules.Message);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Path)
            .MaximumLength(500)
            .When(x => x.Path is not null);

        RuleFor(x => x.Icon)
            .MaximumLength(100)
            .When(x => x.Icon is not null);
    }
}
