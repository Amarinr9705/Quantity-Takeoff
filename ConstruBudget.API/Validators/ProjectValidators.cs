using ConstruBudget.API.DTOs.Requests;
using FluentValidation;

namespace ConstruBudget.API.Validators;

public class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Address).MaximumLength(250);

        RuleFor(x => x.Status).IsInEnum().WithMessage("El estado no es válido.");

        RuleFor(x => x.ClientId)
            .GreaterThan(0).WithMessage("Debe indicar un cliente válido.");
    }
}

public class UpdateProjectRequestValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Address).MaximumLength(250);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.ClientId).GreaterThan(0);
    }
}
