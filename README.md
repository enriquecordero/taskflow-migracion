# Workshop: Migración ASP.NET Web Forms → Angular con GitHub Copilot — Pantalla por pantalla, sin big-bang

## Tabla de Contenidos

- [Introducción](#introducción)
- [Aprenderás a](#aprenderás-a)
- [La App: TaskFlow](#la-app-taskflow)
- [Stack](#stack)
- [Arquitectura: el corte de responsabilidades](#arquitectura-el-corte-de-responsabilidades)
- [Las piezas de Copilot que ya trae el repo](#las-piezas-de-copilot-que-ya-trae-el-repo)
- [Pre-requisitos](#pre-requisitos)
- [Dos ramas: empiezas en `inicio`, comparas con la solución](#dos-ramas-empiezas-en-inicio-comparas-con-la-solución)
- [Clonar y Levantar](#clonar-y-levantar)
- [Agenda del Workshop](#agenda-del-workshop)
- [Ejercicio 0: Punto de partida (el esqueleto vacío)](#ejercicio-0-punto-de-partida-el-esqueleto-vacío)
- [Ejercicio 1: Anatomía del legacy (clasificar responsabilidades)](#ejercicio-1-anatomía-del-legacy-clasificar-responsabilidades)
- [Ejercicio 2: Extraer el contrato de API](#ejercicio-2-extraer-el-contrato-de-api)
- [Ejercicio 3: Migrar el backend (.NET)](#ejercicio-3-migrar-el-backend-net)
- [Ejercicio 4: Migrar la lista (Angular)](#ejercicio-4-migrar-la-lista-angular)
- [Ejercicio 5: Migrar el formulario (Angular)](#ejercicio-5-migrar-el-formulario-angular)
- [Ejercicio 6: Verificar paridad](#ejercicio-6-verificar-paridad)
- [Ejercicio 7: Todo junto — migrar en una frase + MCP](#ejercicio-7-todo-junto--migrar-en-una-frase--mcp)
- [Referencia Rápida](#referencia-rápida)
- [Troubleshooting](#troubleshooting)
- [Recursos y FAQ](#recursos-y-faq)

---

## Introducción

Este workshop práctico tiene un solo objetivo:

**Jubilar una app ASP.NET Web Forms migrándola a Angular + .NET, una pantalla a la vez**, apoyándote en GitHub Copilot ya configurado con el contexto del proyecto.

> **La idea central:** *no se traduce control por control; se migran **responsabilidades**.* Los datos y las reglas de negocio bajan al API (.NET); la presentación y la interacción suben a Angular; los artefactos de WebForms (ViewState, PostBack, `runat="server"`, Master Pages) **se eliminan, no se traducen**.

A diferencia de un workshop de configuración de Copilot, aquí **la config ya viene lista** (`.github/` + `.vscode/`). Tú te concentras en **usarla** para migrar, siguiendo un flujo repetible: analizar → contrato → backend → frontend → paridad.

## Aprenderás a

- **Leer** una pantalla WebForms (`.aspx` + code-behind) y clasificar cada bloque en `MUERE` / `VA AL BACKEND` / `VA A ANGULAR`.
- **Rescatar reglas de negocio** enterradas en el code-behind y volverlas explícitas en el API (validación `400` / conflicto `409`) con test.
- **Definir el contrato REST** antes de escribir una línea de Angular.
- **Migrar el backend** a Minimal APIs de .NET 10 (DTOs, FluentValidation, EF Core).
- **Migrar el frontend** a Angular 19 (standalone, signals, `@if`/`@for`, Reactive Forms).
- **Verificar paridad funcional** con la pantalla original antes de darla por terminada.
- **Acelerar** con prompt files, agentes y MCP: migrar una pantalla completa desde un prompt de una frase.

## La App: TaskFlow

Un gestor de tareas deliberadamente sencillo. En `/legacy` está la versión vieja en Web Forms; tú la reconstruyes en `TaskFlow.Api` + `TaskFlow.Web`.

La pantalla piloto que vas a migrar (antes → después):

```text
   LEGACY (Tareas.aspx)                        DESTINO (Angular + API)
   ------------------------                     -----------------------------
   [ Estado ▼ ] (AutoPostBack)                  <select> + computed()  (filtro en cliente)
   +----------------------------+               @for (t of filtered(); track t.id)
   | Título | Prior | Estado |..|   ─────────▶  <table> desde signal<Task[]>
   | ...GridView + DataBind()  |                GET /api/tasks?status=...
   |  [Eliminar] (RowCommand)  |                deleteTask(id) → DELETE (409 si Done)
   +----------------------------+
   btnGuardar_Click → SQL directo               POST/PUT /api/tasks  (FluentValidation)
   Response.Redirect                            router.navigate(['/tasks'])
```

## Stack

| Capa | Origen (legacy) | Destino |
|------|-----------------|---------|
| Frontend | ASP.NET Web Forms (`.aspx`, ViewState, Master Pages) | Angular 19 (standalone, signals, `inject()`, `@if`/`@for`) |
| Backend | Code-behind con SQL inline (`SqlConnection`) | .NET 10 Minimal APIs + EF Core InMemory + FluentValidation |
| Tests | — | xUnit + FluentAssertions (API), Jasmine + Karma (Angular) |

## Arquitectura: el corte de responsabilidades

```
legacy/                 → Web Forms de referencia (SOLO LECTURA, no corre en macOS)
TaskFlow.Api/           → API .NET 10
  Domain/               → entidades (las creas al migrar)
  Data/                 → DbContext (EF Core InMemory)
  Features/{Recurso}s/  → endpoints + DTOs + validadores por recurso
TaskFlow.Web/           → Angular 19
  src/app/models/       → interfaces que espejan los DTOs
  src/app/services/     → HttpClient services
  src/app/features/     → componentes standalone por recurso
TaskFlow.Tests/         → xUnit
.github/                → configuración de Copilot (el acelerador)
```

Regla de oro del flujo de datos: **la entidad de dominio NUNCA cruza el HTTP; sólo viaja el DTO.**

**El corte de responsabilidades, visto de una pantalla:**

```mermaid
flowchart TB
    L["Tareas.aspx + code-behind<br/>(todo mezclado)"]
    L --> X["MUERE<br/>ViewState · IsPostBack<br/>AutoPostBack · DataBind · Master Page"]
    L --> B["VA AL BACKEND<br/>SQL inline · reglas de negocio"]
    L --> A["VA A ANGULAR<br/>controles · formato · navegación"]
    X --> XD["se elimina"]
    B --> BD["Minimal API + FluentValidation<br/>400 / 409"]
    A --> AD["standalone component<br/>signals + @if/@for"]
```

**El flujo de una petición (fíjate en la frontera del DTO):**

```mermaid
flowchart LR
    subgraph Browser["Angular 19 (browser :4200)"]
        C["TaskListComponent<br/>signal tasks()"] --> S["TaskService<br/>inject(HttpClient)"]
        S --> M["models/task.model.ts<br/>(espeja el DTO)"]
    end
    subgraph Api[".NET 10 API :5100"]
        E["MapTaskEndpoints()"] --> V["FluentValidation"]
        V --> DB[("EF Core InMemory")]
    end
    S -->|"GET /api/tasks (JSON)"| E
    E -->|"TaskResponse (DTO)"| S
    DB -.->|TaskItem NO sale de aquí| E
```

## Las piezas de Copilot que ya trae el repo

Ya están creadas; en cada ejercicio las usas.

| Pieza | Archivo | Para qué |
|-------|---------|----------|
| **Instructions** | `.github/instructions/*.instructions.md` | Reglas que Copilot aplica solo según el archivo que tocas (`applyTo`): legacy, C#, Angular, tests. |
| **Prompt** `/extraer-contrato` | `.github/prompts/extraer-contrato.prompt.md` | Analiza una pantalla legacy → contrato + clasificación. |
| **Prompt** `/migrar-pantalla` | `.github/prompts/migrar-pantalla.prompt.md` | Migra una pantalla completa (back + front + tests). |
| **Agents** | `.github/agents/*.agent.md` | Roles: `asp-analyzer` (solo lee), `api-builder`, `frontend-builder`, `paridad-reviewer`. |
| **Skills** | `.github/skills/*/SKILL.md` | `analisis-legacy` (procedimiento para leer un `.aspx`), `caveman-mode` (respuestas breves). |
| **MCP** | `.vscode/mcp.json` | `angular-cli`: esquemas y buenas prácticas de Angular al día. |

## Pre-requisitos

### Software
- **.NET SDK 10**
- **Node.js 20+** y npm
- **Git**

### Extensiones de VS Code
- **GitHub Copilot** y **GitHub Copilot Chat** (para instructions, prompts, agents, skills y MCP)

### Cuenta
- Una cuenta con **GitHub Copilot** activo.

## Dos ramas: empiezas en `inicio`, comparas con la solución

Igual que un buen kata, tú construyes y luego comparas contra la solución de referencia.

| Rama | Qué contiene | Úsala para |
|------|--------------|-----------|
| **`inicio`** (por defecto) | Esqueleto que compila + `/legacy` + config de Copilot. **Sin pantallas de dominio.** | **Empezar aquí.** Es lo que migras. |
| **`feat/migrar-tareas`** | La pantalla piloto **Tareas** ya migrada (back + front + tests). | **Comparar** los Ejercicios 1–6. |
| **`feat/migrar-proyectos`** | Tareas **y** Proyectos migradas (incluye la regla "nombre único → 409"). | **Comparar** el Ejercicio 7. |

```bash
git switch inicio            # punto de partida (aquí trabajas)
# ...haces los ejercicios...
git switch feat/migrar-tareas # solución de referencia para comparar
git switch inicio            # vuelves a tu trabajo
```

> Consejo: crea una rama por pantalla desde `inicio` — `git switch -c feat/mi-tareas` — y abre un PR por pantalla.

## Clonar y Levantar

```bash
git clone https://github.com/enriquecordero/taskflow-migracion.git
cd taskflow-migracion
git switch inicio
```

**Backend** (API en `http://localhost:5100`):
```bash
dotnet build TaskFlow.slnx
dotnet run --project TaskFlow.Api/TaskFlow.Api.csproj
# verifica: http://localhost:5100/health  →  {"status":"ok"}
```

**Frontend** (SPA en `http://localhost:4200`):
```bash
cd TaskFlow.Web
npm install
npm start
```

> **Nota npm:** el registro público de npm es el esperado. Si tu `npm install` falla con `E401`, tienes un registro privado configurado (p. ej. CodeArtifact) con token vencido: renueva el token o usa `npm install --registry https://registry.npmjs.org/`.

## Agenda del Workshop

| # | Ejercicio | Qué migras | Herramienta Copilot |
|---|-----------|------------|---------------------|
| 0 | Punto de partida | Nada — levantas y exploras el esqueleto | — |
| 1 | Anatomía del legacy | Clasificas `Tareas.aspx` | Skill `analisis-legacy` |
| 2 | Extraer el contrato | Contrato REST de Tareas | Prompt `/extraer-contrato` + `asp-analyzer` |
| 3 | Backend | Entidad, DTOs, validadores, endpoints | Agente `api-builder` |
| 4 | Lista | modelo + service + `task-list` | Agente `frontend-builder` |
| 5 | Formulario | `task-form` (desde `Editar.aspx`) | Agente `frontend-builder` |
| 6 | Paridad | Checklist + tests | Agente `paridad-reviewer` |
| 7 | Todo junto | `Proyectos.aspx` en un prompt | Prompt `/migrar-pantalla` + MCP |

### El flujo de una pantalla, de un vistazo

```mermaid
flowchart LR
    E1["1 · Anatomía<br/>clasificar"] --> E2["2 · Contrato<br/>/extraer-contrato"]
    E2 --> E3["3 · Backend<br/>api-builder"]
    E3 --> E4["4 · Lista<br/>frontend-builder"]
    E4 --> E5["5 · Formulario"]
    E5 --> E6["6 · Paridad<br/>paridad-reviewer"]
    E6 --> E7["7 · Commit<br/>una pantalla = un PR"]
    E7 -.->|repite por pantalla| E1
```

---

## Ejercicio 0: Punto de partida (el esqueleto vacío)

**Objetivo:** entender qué hay y, sobre todo, qué **no** hay todavía.

### Paso 0.1: Levanta el esqueleto
Sigue [Clonar y Levantar](#clonar-y-levantar). El API responde en `/health` y Angular muestra una pantalla de bienvenida. Aún no hay Tareas ni Proyectos: eso lo construyes tú.

### Paso 0.2: Mira lo que sí existe
```bash
ls legacy/                 # Tareas.aspx, Editar.aspx, Proyectos.aspx (referencia)
cat CLAUDE.md              # el "contrato del workshop": reglas y flujo por pantalla
ls .github/prompts .github/agents .github/skills
```

**Resultado esperado:** backend y frontend compilan y arrancan; `TaskFlow.Api/Features/` y `TaskFlow.Web/src/app/features/` están vacíos (sólo un README). Ese hueco es el trabajo.

---

## Ejercicio 1: Anatomía del legacy (clasificar responsabilidades)

**Objetivo:** leer la pantalla vieja y decidir a dónde va cada cosa. No se migra lo que no se entiende.

### Paso 1.1: Abre el legacy
Abre `legacy/Tareas.aspx` y `legacy/Tareas.aspx.cs`. Fíjate en las anotaciones `❌ MUERE`, `⚙️ VA AL BACKEND`, `🅰️ VA A ANGULAR`.

### Paso 1.2: Pide a Copilot la clasificación
En Copilot Chat (modo Agent), con el skill `analisis-legacy` disponible:
```text
Usa el skill analisis-legacy sobre legacy/Tareas.aspx y su code-behind.
Devuélveme la tabla de clasificación (Bloque | MUERE/BACKEND/ANGULAR | Destino)
y la lista de reglas de negocio ocultas.
```

**Resultado esperado** — una tabla como:

| Bloque legacy | Categoría | Destino |
|---|---|---|
| `Page_Load` / `!IsPostBack` | MUERE | `ngOnInit()` |
| `DropDownList AutoPostBack` | MUERE→ANGULAR | `<select>` + `computed()` |
| `GridView` + `DataBind()` | ANGULAR | `@for` sobre `signal<Task[]>` |
| `SELECT ... FROM Tasks` | BACKEND | `GET /api/tasks` |
| `DELETE` + regla "no borrar Done" | BACKEND | `DELETE /api/tasks/{id}` → `204`/`409` |

**Reglas ocultas a rescatar:** no eliminar una tarea `Done`; (en `Editar.aspx`) no editar una `Done`, título obligatorio ≤120, fecha no en el pasado.

---

## Ejercicio 2: Extraer el contrato de API

**Objetivo:** fijar el contrato REST **antes** de generar código. Front y back se alinean sobre él.

### Paso 2.1: Ejecuta el prompt
```text
/extraer-contrato aspx=legacy/Tareas.aspx
```
Usa el agente `asp-analyzer` (**solo lee y reporta, no edita**).

### Paso 2.2: Revisa el contrato propuesto
Debe salir algo como:
```
GET    /api/tasks?status=      → TaskListItemResponse[]
GET    /api/tasks/{id}         → TaskDetailResponse | 404
POST   /api/tasks              → 201 | 400
PUT    /api/tasks/{id}         → 200 | 400 | 404 | 409 (Done)
DELETE /api/tasks/{id}         → 204 | 404 | 409 (Done)
```
Más el JSON de request/response y el **checklist de paridad**. Guarda ese informe: es tu guía para los ejercicios 3–6.

---

## Ejercicio 3: Migrar el backend (.NET)

**Objetivo:** implementar el contrato con las reglas rescatadas y un test por cada una.

### Paso 3.1: Genera el recurso
```text
Actúa como el agente api-builder. Implementa el recurso Task en TaskFlow.Api
según el contrato del ejercicio 2 y las reglas rescatadas del ejercicio 1:
- Domain/TaskItem.cs (enum TaskState, TaskPriority)
- DbSet en TaskFlowDbContext
- Features/Tasks/: DTOs (records), validadores FluentValidation, endpoints CRUD
- reglas: no borrar/editar Done → 409; título obligatorio/≤120 y fecha no pasada → 400
- registra los endpoints en Program.cs
Sigue csharp.instructions.md (records, Results.Problem/ValidationProblem, AsNoTracking).
```

### Paso 3.2: Añade los tests
```text
Genera TaskFlow.Tests/TaskEndpointsTests.cs (xUnit + FluentAssertions,
WebApplicationFactory<Program>, BD InMemory aislada por test) que cubra CRUD
y CADA regla rescatada (borrar Done 409, PUT Done 409, sin título 400, fecha pasada 400).
```

### Paso 3.3: Verifica
```bash
dotnet build TaskFlow.slnx
dotnet test  TaskFlow.Tests/TaskFlow.Tests.csproj
```
**Resultado esperado:** build limpio y tests en verde. Enums viajando como string (`"Todo"`, no `0`) gracias a `JsonStringEnumConverter`.

---

## Ejercicio 4: Migrar la lista (Angular)

**Objetivo:** reemplazar el `GridView` por un componente standalone con signals.

### Paso 4.1: Modelo y servicio
```text
Actúa como frontend-builder. Crea models/task.model.ts (espeja los DTOs) y
services/task.service.ts ({ providedIn: 'root' }, HttpClient, environment.apiUrl).
```

### Paso 4.2: Componente lista
```text
Crea features/tasks/task-list.component.ts (standalone): carga las tareas en ngOnInit
vía el service, filtro por estado con signal + computed (reemplaza el DropDownList),
tabla con @for (track id), fecha dd/MM/yyyy, y borrado que deshabilita el botón en Done.
Nada de CommonModule ni *ngFor. Registra la ruta lazy en app.routes.ts y el enlace en la nav.
```

### Paso 4.3: Pruébalo
Con backend y frontend levantados, entra a `http://localhost:4200/tasks`: la lista debe cargar, filtrar y borrar (con 409 al intentar borrar una `Done`).

---

## Ejercicio 5: Migrar el formulario (Angular)

**Objetivo:** migrar `Editar.aspx` (alta y edición) a Reactive Forms.

### Paso 5.1: Componente formulario
```text
frontend-builder: crea features/tasks/task-form.component.ts (standalone, ReactiveFormsModule)
que sirva para 'tasks/new' y 'tasks/:id/edit':
- lee :id de la ruta; si existe, carga la tarea (GET) y hace patchValue
- RequiredFieldValidator → Validators.required + maxLength(120)
- si la tarea está Done: deshabilita el form y el botón Guardar (paridad con btnGuardar.Enabled=false)
- al guardar: create o update; muestra el mensaje específico del 400 (ValidationProblem) y del 409
- navega a /tasks al terminar (reemplaza Response.Redirect)
Añade las rutas 'tasks/new' y 'tasks/:id/edit'.
```

### Paso 5.2: Pruébalo
Crea una tarea; edítala; intenta editar una `Done` (el botón queda deshabilitado y el API respondería 409).

---

## Ejercicio 6: Verificar paridad

**Objetivo:** demostrar que la pantalla migrada se comporta igual que la vieja.

### Paso 6.1: Corre el revisor
```text
Actúa como el agente paridad-reviewer. Compara legacy/Tareas.aspx(+.cs) y legacy/Editar.aspx(+.cs)
con features/tasks/* y Features/Tasks/*. Reporta cada diferencia observable y termina con
veredicto PARIDAD OK / FALTA PARIDAD.
```

### Paso 6.2: Checklist (Definition of Done)
- [ ] Mismas columnas y orden (Título, Prioridad, Estado, Vence) y orden por `DueDate`.
- [ ] Filtro por estado equivalente.
- [ ] Fecha `dd/MM/yyyy`.
- [ ] Reglas: no borrar/editar `Done` (409), título obligatorio, fecha no pasada (400) — **con test**.
- [ ] Navegación tras guardar.
- [ ] `dotnet build`, `dotnet test` y `ng build` en verde.

### Paso 6.3: Compara con la solución
```bash
git switch feat/migrar-tareas   # mira la referencia
git switch inicio               # vuelve a tu trabajo
```

---

## Ejercicio 7: Todo junto — migrar en una frase + MCP

**Objetivo:** con el patrón ya fijado, migrar la siguiente pantalla casi de un tirón.

### Paso 7.1: Un prompt, una pantalla
```text
/migrar-pantalla recurso=Project aspx=legacy/Proyectos.aspx
```
El prompt encadena todo el flujo (contrato → backend → frontend → tests) siguiendo las instructions. Rescata la regla del legacy: **nombre de proyecto único → 409**.

### Paso 7.2: Apóyate en el MCP de Angular
Con `.vscode/mcp.json` activo, pídele a Copilot que consulte el MCP `angular-cli` para esquemas/mejores prácticas al generar el componente. Así el código sale alineado con la versión real de Angular, no con recuerdos del modelo.

### Paso 7.3: Cierra
Actualiza el inventario de pantallas en `CLAUDE.md` (§8, ⬜ → ✅) y haz un commit: **una pantalla = un commit/PR**.

> Solución de referencia de este ejercicio: rama **`feat/migrar-proyectos`** (`git switch feat/migrar-proyectos`).

---

## Referencia Rápida

### Qué uso cuándo
| Necesito… | Uso |
|-----------|-----|
| Entender una pantalla legacy | Skill `analisis-legacy` |
| Sacar el contrato sin tocar código | `/extraer-contrato` (agente `asp-analyzer`) |
| Migrar una pantalla completa | `/migrar-pantalla` |
| Solo backend / solo frontend | Agente `api-builder` / `frontend-builder` |
| Comprobar que quedó igual | Agente `paridad-reviewer` |
| Respuestas cortas (ahorrar tokens) | Skill `caveman-mode` |

### Equivalencias Web Forms → Angular / API
| Web Forms | Destino |
|-----------|---------|
| `GridView`/`Repeater` + `DataBind()` | `@for` sobre `signal` + `HttpClient` |
| `DropDownList AutoPostBack` | `<select>` + `signal` + `computed()` |
| PostBack / ViewState | Estado local con signals |
| `btnX_Click` (code-behind) | Método del componente que llama al service |
| `Page_Load` / `!IsPostBack` | `ngOnInit()` |
| SQL en el code-behind | Endpoint REST en `Features/` |
| `RequiredFieldValidator` | Reactive Forms + Validators **y** `ValidationProblem` |
| `Response.Redirect` | `router.navigate([...])` |
| `Request.QueryString["id"]` | `route.snapshot.paramMap` |
| `Site.Master` | `AppComponent` (header + nav + `<router-outlet />`) |

### Endpoints del API (tras migrar Tareas)
```
GET    /api/tasks?status=&projectId=   → lista
GET    /api/tasks/{id}                 → detalle | 404
POST   /api/tasks                      → 201 | 400
PUT    /api/tasks/{id}                 → 200 | 400 | 404 | 409
DELETE /api/tasks/{id}                 → 204 | 404 | 409
```

## Troubleshooting

| Síntoma | Causa / arreglo |
|---------|-----------------|
| `npm install` → `E401` | Registro privado con token vencido. Usa `--registry https://registry.npmjs.org/` o renueva el token. |
| El front no llega al API | Revisa `environment.ts` (`apiUrl: http://localhost:5100`) y que el API esté corriendo; CORS ya está abierto en `Program.cs`. |
| El estado sale como número (`0/1/2`) | Falta `JsonStringEnumConverter` en `Program.cs`. |
| `dotnet` no encuentra `Program` en los tests | Debe existir `public partial class Program;` al final de `Program.cs`. |
| `legacy/` no compila | Es normal: Web Forms es .NET Framework (solo Windows). Es material de **referencia**, no se ejecuta. |
| Los prompts `/…` no aparecen | Estás fuera de VS Code o falta la extensión Copilot Chat; los prompt/agent files son de GitHub Copilot. |

## Recursos y FAQ

- **Guía interna del proyecto:** [`CLAUDE.md`](CLAUDE.md) (reglas, flujo por pantalla, inventario, Definition of Done).
- **Notas para agentes / comandos:** [`AGENTS.md`](AGENTS.md).
- **Legacy:** [`legacy/README.md`](legacy/README.md).

**¿Puedo usar Claude Code en vez de Copilot?** Sí: Claude Code lee `CLAUDE.md` y los `.github/skills`. Los `prompts`/`agents` con extensión `.prompt.md`/`.agent.md` son específicos de la extensión de GitHub Copilot, pero puedes pedir lo mismo en lenguaje natural.

**¿Por qué no traducir control por control?** Porque el resultado sería un Angular con forma de Web Forms. Se migran responsabilidades: el corte limpio (datos/reglas al API, UI a Angular) es el objetivo.

**¿Y el despliegue?** El front compila a estáticos (`ng build`) y el API es autónomo. Producción real necesita configurar `fileReplacements` en `angular.json` para `environment.prod.ts` y el `apiUrl` del entorno.
