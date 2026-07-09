using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Features.Tasks;

// DTOs (records). Espejan lo que consume el front Angular. La entidad TaskItem no sale de aquí.

// Fila de la lista (reemplaza las columnas del GridView de Tareas.aspx).
public record TaskListItemResponse(int Id, string Title, TaskPriority Priority, TaskState Status, DateOnly? DueDate);

// Detalle completo (reemplaza la carga de Editar.aspx).
public record TaskDetailResponse(int Id, string Title, string? Description, TaskState Status, TaskPriority Priority, DateOnly? DueDate, int? ProjectId);

// Alta (POST). El estado inicial siempre es Todo, no lo decide el cliente.
public record CreateTaskRequest(string Title, string? Description, TaskPriority Priority, DateOnly? DueDate, int? ProjectId);

// Edición (PUT).
public record UpdateTaskRequest(string Title, string? Description, TaskState Status, TaskPriority Priority, DateOnly? DueDate, int? ProjectId);
