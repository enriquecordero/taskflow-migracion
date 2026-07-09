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

// Integración del recurso Projects. Cubre CRUD y la regla rescatada de Proyectos.aspx.cs:
// no se permiten dos proyectos con el mismo nombre (409).
public class ProjectEndpointsTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ProjectEndpointsTests()
    {
        var dbName = $"TaskFlow-{Guid.NewGuid()}";

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing"); // sin seed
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

    private int SeedProject(string name)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
        var project = new Project { Name = name };
        db.Projects.Add(project);
        db.SaveChanges();
        return project.Id;
    }

    private void SeedTaskInProject(int projectId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
        db.Tasks.Add(new TaskItem { Title = "T", ProjectId = projectId });
        db.SaveChanges();
    }

    [Fact]
    public async Task Post_ConNombreValido_Devuelve201()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "Sitio web" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Post_ConNombreDuplicado_Devuelve409()
    {
        // Arrange
        SeedProject("Sitio web");

        // Act
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "Sitio web" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Post_SinNombre_Devuelve400()
    {
        // Act
        var response = await _client.PostAsJsonAsync("/api/projects", new { name = "" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_DevuelveProyectosConConteoDeTareas()
    {
        // Arrange
        var id = SeedProject("API de pagos");
        SeedTaskInProject(id);
        SeedTaskInProject(id);

        // Act
        var items = await _client.GetFromJsonAsync<List<ProjectListItemDto>>("/api/projects");

        // Assert
        items.Should().ContainSingle(p => p.Name == "API de pagos" && p.TaskCount == 2);
    }

    [Fact]
    public async Task Delete_ProyectoExistente_Devuelve204()
    {
        // Arrange
        var id = SeedProject("Temporal");

        // Act
        var response = await _client.DeleteAsync($"/api/projects/{id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Delete_ProyectoInexistente_Devuelve404()
    {
        // Act
        var response = await _client.DeleteAsync("/api/projects/9999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    private record ProjectListItemDto(int Id, string Name, int TaskCount);
}
