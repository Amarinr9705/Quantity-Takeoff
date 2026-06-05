using ConstruBudget.API.DTOs.Requests;
using FluentValidation;

namespace ConstruBudget.API.Validators;

public class CreateChapterRequestValidator : AbstractValidator<CreateChapterRequest>
{
    public CreateChapterRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Order).GreaterThanOrEqualTo(0);
    }
}

public class UpdateChapterRequestValidator : AbstractValidator<UpdateChapterRequest>
{
    public UpdateChapterRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Order).GreaterThanOrEqualTo(0);
    }
}

public class CreateActivityRequestValidator : AbstractValidator<CreateActivityRequest>
{
    public CreateActivityRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Unit).IsInEnum();
        RuleFor(x => x.ChapterId).GreaterThan(0).WithMessage("Debe indicar un capítulo válido.");
    }
}

public class UpdateActivityRequestValidator : AbstractValidator<UpdateActivityRequest>
{
    public UpdateActivityRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Unit).IsInEnum();
        RuleFor(x => x.ChapterId).GreaterThan(0);
    }
}
