namespace TaskFlow.Api.Features.Projects;

// DTOs (records). La entidad Project no sale de aquí.

// Fila de la lista: nombre + conteo de tareas (reemplaza el Repeater con Eval("TaskCount")).
public record ProjectListItemResponse(int Id, string Name, int TaskCount);

// Detalle simple.
public record ProjectResponse(int Id, string Name);

// Alta (POST). El único dato que aporta el cliente es el nombre.
public record CreateProjectRequest(string Name);
