# TaskFlow — Instrucciones de proyecto (migración ASP.NET Web Forms → Angular)

> Migración **incremental** de las pantallas de TaskFlow desde ASP.NET Web Forms
> (`/legacy`, solo lectura) a Angular 19 + un backend nuevo en .NET 10.

## Estructura del repositorio

- `legacy/` — código Web Forms original (`.aspx` + code-behind). **Solo lectura**, referencia.
- `TaskFlow.Api/` — API REST nueva en .NET 10 (Minimal APIs, EF Core InMemory, FluentValidation).
- `TaskFlow.Web/` — SPA Angular 19 (standalone components + signals).
- `TaskFlow.Tests/` — pruebas de integración del API (xUnit + FluentAssertions).
- `.github/` — configuración de Copilot: instructions, prompts, agents, skills.

## Stack destino

### Backend (`TaskFlow.Api`)
- .NET 10, C# con `nullable` e `implicit usings` activados.
- Minimal APIs organizadas por feature (una carpeta por recurso bajo `Features/`).
- Entity Framework Core (InMemory en desarrollo).
- **Nunca** exponer entidades de dominio; siempre DTOs (`record`).
- Errores con `Results.Problem` / `ProblemDetails` (RFC 7807).
- Validación con FluentValidation → `Results.ValidationProblem()` cuando falla.

### Frontend (`TaskFlow.Web`)
- Angular 19, standalone components (sin NgModules).
- Signals para estado; `inject()` en vez de constructor injection.
- Control flow `@if`/`@for` (nunca `*ngIf`/`*ngFor`, nunca `CommonModule`).
- Lazy loading con `loadComponent`. URL del API desde `environment.apiUrl`.
- Modelos en `models/` espejando los DTOs del backend.

## Reglas de MIGRACIÓN (lo propio de este proyecto)

1. **Corte de responsabilidades.** Todo lo que sea *datos o reglas de negocio* va al backend (.NET); todo lo que sea *presentación/interacción* va a Angular. ViewState, postbacks, `runat="server"` y Master Pages **no se traducen: se eliminan**.
2. **El contrato primero.** Antes de generar Angular, define el contrato REST (rutas, query params, forma del JSON, códigos HTTP). Front y back deben quedar alineados.
3. **Rescatar reglas ocultas.** Cualquier regla de negocio encontrada en un `code-behind` (`.aspx.cs`) debe volverse explícita en la API (validación o `409`) **y** quedar cubierta por un test antes de dar por migrada la pantalla.
4. **Paridad funcional.** Una pantalla migrada debe producir el mismo resultado observable que la legacy (mismas columnas, filtros, formatos, reglas). Verificar con checklist de paridad.
5. **Incremental y reversible.** Cada pantalla se migra de forma independiente (Strangler Fig). No hay "big bang". Una pantalla = un commit/PR.
6. **No modificar el legacy.** El código de `/legacy` es solo referencia: su lógica se reimplementa, no se parchea.

## Convenciones de nombres
- **C#**: `PascalCase` tipos/métodos, `camelCase` variables, `_camelCase` campos privados.
- **TypeScript**: `camelCase` variables/funciones, `PascalCase` tipos, `kebab-case` archivos.
- Dominio en español (`Tareas`, `Proyectos`), técnica/código en inglés (`TaskListComponent`, `MapTaskEndpoints`).

## Tests
- Backend: xUnit + FluentAssertions, Arrange-Act-Assert, integración con `WebApplicationFactory<Program>`.
- Frontend: Jasmine + Karma, `TestBed` con `provideHttpClientTesting`.

## Herramientas de Copilot en este repo
- Prompt `/extraer-contrato` (agente `asp-analyzer`) → analiza una pantalla legacy y produce contrato + clasificación.
- Prompt `/migrar-pantalla` → genera backend + frontend + tests de una pantalla.
- Agentes: `asp-analyzer`, `api-builder`, `frontend-builder`, `paridad-reviewer`.
- Skill `analisis-legacy` → procedimiento para leer un `.aspx`/`.aspx.cs`.
- MCP `angular-cli` (ver `.vscode/mcp.json`) → esquemas y buenas prácticas de Angular al día.
