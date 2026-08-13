using DMS.Application.Common;
using FluentValidation;

namespace DMS.Application.Features.Organization.Positions;

public sealed class CreatePositionRequestValidator : AbstractValidator<CreatePositionRequest>
{
    public CreatePositionRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty();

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

        RuleFor(x => x.BranchIds)
            .NotNull();

        RuleFor(x => x.DepartmentIds)
            .NotNull();
    }
}

public sealed class UpdatePositionRequestValidator : AbstractValidator<UpdatePositionRequest>
{
    public UpdatePositionRequestValidator()
    {
        RuleFor(x => x.CompanyId)
            .NotEmpty();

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

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.BranchIds)
            .NotNull();

        RuleFor(x => x.DepartmentIds)
            .NotNull();
    }
}
