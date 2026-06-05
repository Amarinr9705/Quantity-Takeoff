using ConstruBudget.API.DTOs.Requests;
using FluentValidation;

namespace ConstruBudget.API.Validators;

public class CreateProjectActivityRequestValidator : AbstractValidator<CreateProjectActivityRequest>
{
    public CreateProjectActivityRequestValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0);
        RuleFor(x => x.ActivityId).GreaterThan(0);

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad de obra debe ser mayor que cero.");

        RuleFor(x => x.Notes).MaximumLength(500);
    }
}

public class UpdateProjectActivityRequestValidator : AbstractValidator<UpdateProjectActivityRequest>
{
    public UpdateProjectActivityRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad de obra debe ser mayor que cero.");

        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
