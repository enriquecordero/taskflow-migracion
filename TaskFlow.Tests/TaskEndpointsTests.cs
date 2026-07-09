using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;

namespace TaskFlow.Tests;

// Integración del recurso Tasks. Cubre el CRUD y CADA regla de negocio rescatada
// del legacy (Tareas.aspx.cs / Editar.aspx.cs).
public class TaskEndpointsTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public TaskEndpointsTests()
    {
        // Nombre calculado UNA vez por test: todas las instancias de DbContext de este
        // test comparten la misma BD InMemory (si el Guid fuera por-contexto, cada request
        // vería una BD vacía distinta).
        var dbName = $"TaskFlow-{Guid.NewGuid()}";

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // Entorno "Testing": Program NO siembra datos → cada test parte de BD vacía.
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TaskFlowDbContext>));
                if (descriptor is not null) services.Remove(descriptor);

                services.AddDbContext<TaskFlowDbContext>(options =>
                    options.UseInMemoryDatabase(dbName));
            });
        });
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    // Inserta una tarea directamente en la BD (para preparar estados como Done).
    private int SeedTask(TaskState status)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
        var task = new TaskItem { Title = "Sembrada", Status = status, Priority = TaskPriority.Medium };
        db.Tasks.Add(task);
        db.SaveChanges();
        return task.Id;
    }

    private static object NewTask(string title = "Nueva", string? dueDate = null) =>
        new { title, description = (string?)null, priority = "Medium", dueDate, projectId = (int?)null };

    [Fact]
    public async Task Post_ConDatosValidos_Devuelve201()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", NewTask("Diseñar el API"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Get_TrasCrear_DevuelveLaTareaEnLaLista()
    {
        // Arrange
        await _client.PostAsJsonAsync("/api/tasks", NewTask("Migrar Tareas"));

        // Act
        var items = await _client.GetFromJsonAsync<List<TaskListItemDto>>("/api/tasks");

        // Assert
        items.Should().ContainSingle(t => t.Title == "Migrar Tareas");
    }

    [Fact]
    public async Task Post_SinTitulo_Devuelve400()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", NewTask(title: ""));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_ConFechaEnElPasado_Devuelve400()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", NewTask(dueDate: "2000-01-01"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Delete_TareaCompletada_Devuelve409()
    {
        // Arrange
        var id = SeedTask(TaskState.Done);

        // Act
        var response = await _client.DeleteAsync($"/api/tasks/{id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Delete_TareaPendiente_Devuelve204()
    {
        // Arrange
        var id = SeedTask(TaskState.Todo);

        // Act
        var response = await _client.DeleteAsync($"/api/tasks/{id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Put_TareaCompletada_Devuelve409()
    {
        // Arrange
        var id = SeedTask(TaskState.Done);
        var body = new { title = "Cambiada", description = (string?)null, status = "Done", priority = "Medium", dueDate = (string?)null, projectId = (int?)null };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/tasks/{id}", body);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // DTO local sólo para deserializar en el test.
    private record TaskListItemDto(int Id, string Title, string Priority, string Status, string? DueDate);
}
