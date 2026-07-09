# AGENTS.md

## Propósito

TaskFlow es un repo de workshop para **migrar** una app ASP.NET Web Forms (`legacy/`, solo
lectura) a un backend **.NET 10 Minimal API** (`TaskFlow.Api`) + frontend **Angular 19**
(`TaskFlow.Web`). Usa estas notas para hacer cambios seguros y consistentes.

## Referencias canónicas

- Guía de migración: [CLAUDE.md](CLAUDE.md)
- Convenciones de Copilot: [.github/copilot-instructions.md](.github/copilot-instructions.md)

No dupliques bloques grandes de documentación en comentarios de código o notas de PR; enlaza.

## Tecnologías

- Backend: .NET 10 Minimal APIs, EF Core InMemory, FluentValidation
- Frontend: Angular 19 standalone components, signals, TypeScript
- Tests: xUnit + FluentAssertions (backend), Jasmine + Karma (frontend)

## Disposición del repo

- `legacy/`: pantallas Web Forms de origen. **Solo lectura**, no compila en macOS/.NET 10.
- `TaskFlow.Api/`: Minimal API. Empieza con `/health`; las features se añaden al migrar.
- `TaskFlow.Tests/`: pruebas de integración con `WebApplicationFactory<Program>`.
- `TaskFlow.Web/`: SPA Angular. Empieza con shell + Home; las pantallas se añaden al migrar.

## Comandos de build y test

```bash
dotnet restore TaskFlow.Api/TaskFlow.Api.csproj
dotnet build   TaskFlow.Api/TaskFlow.Api.csproj
dotnet run     --project TaskFlow.Api/TaskFlow.Api.csproj
dotnet test    TaskFlow.Tests/TaskFlow.Tests.csproj
# También sirve la solución completa:
dotnet build   TaskFlow.slnx

cd TaskFlow.Web && npm install
npm start                    # ng serve
npm test -- --watch=false    # ng test, una sola pasada (sin watch)
npm run build                # ng build
```

## Convenciones (resumen)

- Backend: DTOs como `record` (la entidad nunca cruza el HTTP), `Results.Problem`/`ValidationProblem`, `AsNoTracking()` en lecturas, features por recurso en `Features/`.
- Frontend: standalone components, `signal`/`computed`, `inject()`, `@if`/`@for` (sin `CommonModule`), servicios `{ providedIn: 'root' }`, modelos que espejan los DTOs.
- Migración: reglas de negocio del legacy → validación/`409` en el API **con test**. No traduzcas control por control; reconstruye responsabilidades. Detalle en `.github/instructions/migracion.instructions.md`.

## Reglas duras

- No edites nada dentro de `legacy/`: es referencia.
- Una pantalla = un commit/PR. Actualiza el inventario en `CLAUDE.md` al terminar.
