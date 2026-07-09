using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Domain;
using TaskFlow.Api.Features.Projects;
using TaskFlow.Api.Features.Tasks;

var builder = WebApplication.CreateBuilder(args);

// EF Core InMemory: base de datos en memoria para el workshop (sin instalar SQL Server).
builder.Services.AddDbContext<TaskFlowDbContext>(options =>
    options.UseInMemoryDatabase("TaskFlow"));

// FluentValidation: descubre validadores en este ensamblado.
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Enums como string en el JSON ("Todo"/"Done", no 0/2) para que el front los reciba legibles.
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// CORS abierto para que el front Angular consuma el API en desarrollo.
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseCors();

// Health check: prueba de vida del API.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Pantallas migradas: cada una registra aquí su grupo de endpoints.
app.MapTaskEndpoints();
app.MapProjectEndpoints();

// Datos de ejemplo sólo en desarrollo (los tests usan otro entorno y BD aislada).
if (app.Environment.IsDevelopment())
    SeedData(app);

app.Run();

// Semilla de tareas para poder ver la pantalla funcionando en `dotnet run`.
static void SeedData(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
    if (db.Tasks.Any() || db.Projects.Any()) return;

    var web = new Project { Name = "Sitio web" };
    var api = new Project { Name = "API de pagos" };
    db.Projects.AddRange(web, api);
    db.SaveChanges();

    var hoy = DateOnly.FromDateTime(DateTime.Today);
    db.Tasks.AddRange(
        new TaskItem { Title = "Diseñar el API", Priority = TaskPriority.High, Status = TaskState.InProgress, DueDate = hoy.AddDays(3), ProjectId = api.Id },
        new TaskItem { Title = "Migrar Tareas.aspx", Priority = TaskPriority.Medium, Status = TaskState.Todo, DueDate = hoy.AddDays(7), ProjectId = web.Id },
        new TaskItem { Title = "Configurar Copilot", Priority = TaskPriority.Low, Status = TaskState.Done, DueDate = hoy.AddDays(-2) }
    );
    db.SaveChanges();
}

// Necesario para que WebApplicationFactory<Program> (tests de integración) vea la clase.
public partial class Program;
