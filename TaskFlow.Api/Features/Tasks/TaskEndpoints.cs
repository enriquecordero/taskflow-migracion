using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Features.Tasks;

// Reemplaza TODO el acceso a datos y las reglas de negocio que vivían en Tareas.aspx.cs
// y Editar.aspx.cs. La presentación (GridView, DropDownList) se fue a Angular.
public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("Tasks");

        // GET /api/tasks?status=&projectId=  (reemplaza CargarTareas + el filtro del DropDownList)
        group.MapGet("/", async (TaskFlowDbContext db, TaskState? status, int? projectId) =>
        {
            var query = db.Tasks.AsNoTracking().AsQueryable();
            if (status is not null) query = query.Where(t => t.Status == status);
            if (projectId is not null) query = query.Where(t => t.ProjectId == projectId);

            var items = await query
                .OrderBy(t => t.DueDate)
                .Select(t => new TaskListItemResponse(t.Id, t.Title, t.Priority, t.Status, t.DueDate))
                .ToListAsync();

            return Results.Ok(items);
        });

        // GET /api/tasks/{id}  (reemplaza la carga de Editar.aspx)
        group.MapGet("/{id:int}", async (int id, TaskFlowDbContext db) =>
            await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id) is { } t
                ? Results.Ok(ToDetail(t))
                : Results.NotFound());

        // POST /api/tasks  (reemplaza el INSERT de btnGuardar_Click)
        group.MapPost("/", async (CreateTaskRequest req, IValidator<CreateTaskRequest> validator, TaskFlowDbContext db) =>
        {
            var validation = await validator.ValidateAsync(req);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var task = new TaskItem
            {
                Title = req.Title.Trim(),
                Description = req.Description,
                Priority = req.Priority,
                DueDate = req.DueDate,
                ProjectId = req.ProjectId,
                Status = TaskState.Todo // el estado inicial no lo decide el cliente
            };
            db.Tasks.Add(task);
            await db.SaveChangesAsync();

            return Results.Created($"/api/tasks/{task.Id}", ToDetail(task));
        });

        // PUT /api/tasks/{id}  (reemplaza el UPDATE de btnGuardar_Click)
        group.MapPut("/{id:int}", async (int id, UpdateTaskRequest req, IValidator<UpdateTaskRequest> validator, TaskFlowDbContext db) =>
        {
            var task = await db.Tasks.FindAsync(id);
            if (task is null) return Results.NotFound();

            var validation = await validator.ValidateAsync(req);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            // Regla rescatada de Editar.aspx.cs: una tarea completada no puede editarse.
            if (task.Status == TaskState.Done)
                return Results.Problem("Una tarea completada no puede editarse.", statusCode: StatusCodes.Status409Conflict);

            task.Title = req.Title.Trim();
            task.Description = req.Description;
            task.Status = req.Status;
            task.Priority = req.Priority;
            task.DueDate = req.DueDate;
            task.ProjectId = req.ProjectId;
            await db.SaveChangesAsync();

            return Results.Ok(ToDetail(task));
        });

        // DELETE /api/tasks/{id}  (reemplaza gvTareas_RowCommand + su regla enterrada)
        group.MapDelete("/{id:int}", async (int id, TaskFlowDbContext db) =>
        {
            var task = await db.Tasks.FindAsync(id);
            if (task is null) return Results.NotFound();

            // Regla rescatada de Tareas.aspx.cs: no se puede eliminar una tarea completada.
            if (task.Status == TaskState.Done)
                return Results.Problem("No se puede eliminar una tarea completada.", statusCode: StatusCodes.Status409Conflict);

            db.Tasks.Remove(task);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return app;
    }

    private static TaskDetailResponse ToDetail(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Status, t.Priority, t.DueDate, t.ProjectId);
}
