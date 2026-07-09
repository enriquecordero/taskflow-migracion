using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Features.Projects;

// Reemplaza el acceso a datos y la regla de negocio de Proyectos.aspx.cs.
// El Repeater y el alta rápida se van a Angular.
public static class ProjectEndpoints
{
    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/projects").WithTags("Projects");

        // GET /api/projects  (reemplaza CargarProyectos: nombre + conteo de tareas, orden por nombre)
        group.MapGet("/", async (TaskFlowDbContext db) =>
        {
            var items = await db.Projects
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new ProjectListItemResponse(
                    p.Id,
                    p.Name,
                    db.Tasks.Count(t => t.ProjectId == p.Id)))
                .ToListAsync();

            return Results.Ok(items);
        });

        // GET /api/projects/{id}
        group.MapGet("/{id:int}", async (int id, TaskFlowDbContext db) =>
            await db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id) is { } p
                ? Results.Ok(new ProjectResponse(p.Id, p.Name))
                : Results.NotFound());

        // POST /api/projects  (reemplaza btnCrear_Click)
        group.MapPost("/", async (CreateProjectRequest req, IValidator<CreateProjectRequest> validator, TaskFlowDbContext db) =>
        {
            var validation = await validator.ValidateAsync(req);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var name = req.Name.Trim();

            // Regla rescatada de Proyectos.aspx.cs: no se permiten dos proyectos con el mismo nombre.
            if (await db.Projects.AnyAsync(p => p.Name == name))
                return Results.Problem("Ya existe un proyecto con ese nombre.", statusCode: StatusCodes.Status409Conflict);

            var project = new Project { Name = name };
            db.Projects.Add(project);
            await db.SaveChangesAsync();

            return Results.Created($"/api/projects/{project.Id}", new ProjectResponse(project.Id, project.Name));
        });

        // DELETE /api/projects/{id}
        group.MapDelete("/{id:int}", async (int id, TaskFlowDbContext db) =>
        {
            var project = await db.Projects.FindAsync(id);
            if (project is null) return Results.NotFound();

            db.Projects.Remove(project);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return app;
    }
}
