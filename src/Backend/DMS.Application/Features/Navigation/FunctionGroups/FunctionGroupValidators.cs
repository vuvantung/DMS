using DMS.Application.Common;
using FluentValidation;

namespace DMS.Application.Features.Navigation.FunctionGroups;

public sealed class CreateFunctionGroupRequestValidator : AbstractValidator<CreateFunctionGroupRequest>
{
    public CreateFunctionGroupRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(CodeRules.Pattern)
            .WithMessage(CodeRules.Message);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => x.Description is not null);
    }
}

public sealed class UpdateFunctionGroupRequestValidator : AbstractValidator<UpdateFunctionGroupRequest>
{
    public UpdateFunctionGroupRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches(CodeRules.Pattern)
            .WithMessage(CodeRules.Message);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .When(x => x.Description is not null);
    }
}
