using FluentValidation;

namespace TaskFlow.Api.Features.Projects;

// Regla sobre los datos de entrada (→ 400). La regla de "nombre único" depende del estado
// de la BD, así que vive en el endpoint como 409 (igual que las reglas de estado en Tasks).
public class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar 100 caracteres.");
    }
}
