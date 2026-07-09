using FluentValidation;

namespace TaskFlow.Api.Features.Tasks;

// Reglas de negocio rescatadas del code-behind, ahora explícitas y testeables.
// Las que dependen del ESTADO ACTUAL de la tarea (no editar/eliminar Done) viven en los
// endpoints como 409; aquí van las reglas sobre los datos de entrada (→ 400 ValidationProblem).

public class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(120).WithMessage("El título no puede superar 120 caracteres.");

        RuleFor(x => x.DueDate)
            .Must(NoEstaEnElPasado).WithMessage("La fecha de vencimiento no puede estar en el pasado.");
    }

    internal static bool NoEstaEnElPasado(DateOnly? due) =>
        due is null || due.Value >= DateOnly.FromDateTime(DateTime.Today);
}

public class UpdateTaskRequestValidator : AbstractValidator<UpdateTaskRequest>
{
    public UpdateTaskRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(120).WithMessage("El título no puede superar 120 caracteres.");

        RuleFor(x => x.DueDate)
            .Must(CreateTaskRequestValidator.NoEstaEnElPasado)
            .WithMessage("La fecha de vencimiento no puede estar en el pasado.");
    }
}
