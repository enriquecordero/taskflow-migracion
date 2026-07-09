using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// EF Core InMemory: base de datos en memoria para el workshop (sin instalar SQL Server).
builder.Services.AddDbContext<TaskFlowDbContext>(options =>
    options.UseInMemoryDatabase("TaskFlow"));

// FluentValidation: descubre validadores en este ensamblado.
// Aún no hay validadores; los añades al migrar cada pantalla.
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// CORS abierto para que el front Angular (localhost:4200) consuma el API en desarrollo.
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseCors();

// Health check: prueba de vida del API. Sirve para verificar que el esqueleto arranca
// antes de migrar la primera pantalla.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// ────────────────────────────────────────────────────────────────────────────
// PUNTO DE EXTENSIÓN DE LA MIGRACIÓN
// Cada pantalla legacy migrada registra aquí su grupo de endpoints, por ejemplo:
//
//     app.MapTaskEndpoints();       // Features/Tasks/TaskEndpoints.cs
//     app.MapProjectEndpoints();    // Features/Projects/ProjectEndpoints.cs
//
// Sigue el prompt `/migrar-pantalla` y las convenciones de `.github/instructions/`.
// ────────────────────────────────────────────────────────────────────────────

app.Run();

// Necesario para que WebApplicationFactory<Program> (tests de integración) vea la clase.
public partial class Program;
