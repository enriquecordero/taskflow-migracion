---
description: Migra una pantalla ASP legacy completa a Angular + .NET (backend, frontend y tests) siguiendo las convenciones del proyecto.
argument-hint: recurso=<Recurso> aspx=<ruta-al-.aspx>
agent: agent
---

# Migrar pantalla: ${input:recurso:Recurso} (desde ${input:aspx:legacy/Tareas.aspx})

Migra la pantalla legacy **${input:aspx}** al recurso **${input:recurso}** en la arquitectura destino. `{Recurso}` es PascalCase; `{recurso}` es minúsculas (carpetas, archivos, rutas URL).

Antes de escribir código, **muéstrame el plan** (ver `CLAUDE.md` → "Flujo por pantalla"). Sigue `.github/instructions/` (migracion, csharp, angular, test).

## Paso 0 — Contrato
Si aún no existe, deriva el contrato de API a partir del legacy (clasificación de responsabilidades + reglas de negocio ocultas — usa el skill `analisis-legacy`). Reimplementa la responsabilidad en la capa correcta; **no traduzcas control por control**.

## Backend (.NET — respeta `csharp.instructions.md`)
1. **Entidad** en `TaskFlow.Api/Domain/{Recurso}.cs` (si no existe).
2. **DbSet** en `TaskFlow.Api/Data/TaskFlowDbContext.cs`.
3. **DTOs** en `Features/{Recurso}s/{Recurso}Dto.cs`: `{Recurso}Response`, `Create{Recurso}Request`, `Update{Recurso}Request` (records). La entidad NUNCA cruza el HTTP.
4. **Validadores** con FluentValidation en `Features/{Recurso}s/{Recurso}Validators.cs`, incluyendo cada **regla de negocio rescatada** del code-behind.
5. **Endpoints** CRUD en `Features/{Recurso}s/{Recurso}Endpoints.cs` con `MapGroup`, DTOs, `Results.Problem`/`ValidationProblem` y `AsNoTracking()` en lecturas.
6. **Registrar** en `Program.cs` (`app.Map{Recurso}Endpoints();`).

## Frontend (Angular — respeta `angular.instructions.md`)
7. **Modelo** en `models/{recurso}.model.ts` espejando los DTOs.
8. **Servicio** en `services/{recurso}.service.ts` (`{ providedIn: 'root' }`, `HttpClient`, `environment.apiUrl`).
9. **Componente(s)** standalone en `features/{recurso}/` — lista y/o formulario según la pantalla — con signals, `@if`/`@for`, `inject()`, sin `CommonModule`.
10. **Ruta lazy** en `app.routes.ts` (`loadComponent`) y **enlace** en la nav de `app.component.ts`.

## Tests
11. Backend: `TaskFlow.Tests/{Recurso}EndpointsTests.cs` — cubre CRUD y **cada regla de negocio rescatada** (Arrange-Act-Assert, BD InMemory aislada por test).
12. Frontend: `.spec.ts` del componente — filtro/estado/validación con `provideHttpClientTesting`.

## Cierre
13. Genera la **checklist de paridad** contra la pantalla legacy y confirma que `dotnet build`, `dotnet test` y `ng build` corren limpios.

Si faltan propiedades de la entidad o alguna regla es ambigua, **pregunta antes de asumir**.
