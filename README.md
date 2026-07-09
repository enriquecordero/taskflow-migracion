# Workshop — Migración ASP.NET Web Forms → Angular con GitHub Copilot

Repo **punto de partida** (rama `inicio`) para practicar la migración de una app ASP.NET
Web Forms a **Angular 19 + .NET 10**, apoyándote en la configuración de Copilot del repo
(**instructions + prompts + agents + skills + MCP**).

La idea: las pantallas viejas viven en `legacy/` (solo lectura); tú las **mueves** a
`TaskFlow.Web` (Angular) y `TaskFlow.Api` (.NET) una por una, con Copilot haciendo el trabajo
pesado y el repo aportando el contexto.

## Qué hay en el repo

| Carpeta | Qué es |
|---------|--------|
| `legacy/` | Pantallas ASP.NET Web Forms originales (`.aspx` + code-behind). **Solo lectura.** |
| `TaskFlow.Api/` | Esqueleto de API .NET 10 que **ya compila** (`/health`), sin features de dominio. |
| `TaskFlow.Web/` | Esqueleto Angular 19 que **ya arranca** (shell + Home), sin pantallas de dominio. |
| `TaskFlow.Tests/` | Proyecto xUnit con una prueba de humo del `/health`. |
| `.github/` | Config de Copilot: `copilot-instructions.md`, `instructions/`, `prompts/`, `agents/`, `skills/`. |
| `.vscode/mcp.json` | Servidor MCP `angular-cli`. |
| `CLAUDE.md` | Guía de migración (objetivo, reglas, flujo por pantalla, inventario, DoD). |

El estado inicial es deliberado: **el backend y el frontend están vacíos de dominio**. Ese
hueco es el trabajo del workshop.

## Pre-requisitos

- .NET SDK 10
- Node.js 20+ y npm
- VS Code + extensión **GitHub Copilot** (para instructions/prompts/agents/skills/MCP)

## Puesta en marcha

```bash
# Backend
dotnet build TaskFlow.Api/TaskFlow.Api.csproj
dotnet run   --project TaskFlow.Api/TaskFlow.Api.csproj   # http://localhost:5100/health

# Tests del backend
dotnet test  TaskFlow.Tests/TaskFlow.Tests.csproj

# Frontend
cd TaskFlow.Web
npm install
npm start        # http://localhost:4200
npm test -- --watch=false
```

## El flujo del workshop

Migra **una pantalla por iteración**. Empieza por el piloto `legacy/Tareas.aspx`.

1. **Analiza** el legacy y saca el contrato:
   ```
   /extraer-contrato aspx=legacy/Tareas.aspx
   ```
   (usa el agente `asp-analyzer` — solo lee y reporta).
2. **Migra** la pantalla completa (backend + frontend + tests):
   ```
   /migrar-pantalla recurso=Task aspx=legacy/Tareas.aspx
   ```
3. **Registra** la ruta en `TaskFlow.Web/src/app/app.routes.ts` y el enlace en `app.component.ts`.
4. **Verifica** paridad con la pantalla vieja (agente `paridad-reviewer`) y que
   `dotnet build`, `dotnet test` y `ng build` estén verdes.
5. **Actualiza** el inventario en `CLAUDE.md` (⬜ → ✅) y haz un commit (una pantalla = un commit).

Todo el detalle está en [`CLAUDE.md`](CLAUDE.md). Las reglas por tipo de archivo se aplican
solas gracias a los `applyTo` de `.github/instructions/`.

## Cómo se usan las piezas de Copilot

- **Instructions** (`.github/instructions/*.instructions.md`): reglas que Copilot aplica según el archivo que tocas (`legacy/**`, `TaskFlow.Api/**`, `TaskFlow.Web/**`, tests).
- **Prompts** (`.github/prompts/*.prompt.md`): comandos reutilizables `/extraer-contrato`, `/migrar-pantalla`.
- **Agents** (`.github/agents/*.agent.md`): roles — `asp-analyzer` (solo lectura), `api-builder`, `frontend-builder`, `paridad-reviewer`.
- **Skills** (`.github/skills/*/SKILL.md`): `analisis-legacy` (procedimiento para leer un `.aspx`), `caveman-mode` (respuestas breves).
- **MCP** (`.vscode/mcp.json`): `angular-cli` da a Copilot esquemas y buenas prácticas de Angular actualizadas.

> Estas piezas son de **GitHub Copilot**. Claude Code lee `CLAUDE.md` y también los `.github/skills`;
> los `prompts`/`agents` de Copilot son específicos de esa extensión.

## Nota sobre la rama

Este repo se entrega en la rama **`inicio`**: representa el estado antes de migrar nada.
Sugerencia: crea una rama por pantalla (`feat/migrar-tareas`) y abre un PR por pantalla.
