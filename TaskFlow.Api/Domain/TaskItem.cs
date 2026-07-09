namespace TaskFlow.Api.Domain;

// Nota: se llama TaskState (no TaskStatus) para no chocar con System.Threading.Tasks.TaskStatus,
// que entra por los implicit usings y provocaría ambigüedad (CS0104).
public enum TaskState { Todo, InProgress, Done }

public enum TaskPriority { Low, Medium, High }

// Entidad de dominio. Reemplaza la tabla `Tasks` que el legacy consultaba por SQL directo.
// NUNCA cruza la frontera HTTP: hacia el cliente sólo viajan los DTOs de Features/Tasks.
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskState Status { get; set; } = TaskState.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateOnly? DueDate { get; set; }
    public int? ProjectId { get; set; }
}
