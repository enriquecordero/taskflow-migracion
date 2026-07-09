# Proyecto: Migración ASP.NET Web Forms → Angular (TaskFlow)

Este archivo lo leen Claude Code / GitHub Copilot en cada sesión. Define **QUÉ** migramos,
**CÓMO**, y las reglas que mantienen consistencia entre pantallas.

## 1. Objetivo

Migrar TaskFlow desde **ASP.NET Web Forms** (páginas `.aspx` con code-behind y ViewState)
a una arquitectura moderna:

- **Frontend:** Angular 19 (standalone components + signals)
- **Backend:** API REST en .NET 10 (stateless, JSON)
- **Estrategia:** una pantalla completa por iteración (API + front + prueba). Strangler Fig.

El resultado es un SPA que consume el API, desplegable como estáticos + API independiente.

## 2. Estructura del repositorio

```
legacy/         → código Web Forms original (SOLO LECTURA, referencia)
TaskFlow.Api/   → API .NET 10 nueva (Minimal APIs, EF Core InMemory, FluentValidation)
TaskFlow.Web/   → app Angular 19 nueva
TaskFlow.Tests/ → pruebas de integración del API (xUnit)
.github/        → configuración de Copilot (instructions, prompts, agents, skills)
CLAUDE.md       → este archivo
```

> ⚠️ `legacy/` es **.NET Framework (solo Windows)**: no compila en macOS/.NET 10. Es referencia, no se ejecuta.

## 3. Reglas de migración (obligatorias)

Cada `.aspx` + code-behind → **3 piezas**:
1. Un endpoint/grupo en el API (`TaskFlow.Api/Features/`).
2. Un service Angular tipado (`TaskFlow.Web/src/app/services`).
3. Un componente standalone Angular (`TaskFlow.Web/src/app/features`).

Equivalencias fijas:

| Web Forms | Angular / API |
|-----------|---------------|
| `GridView`/`Repeater` + `DataBind()` | `@for` sobre una `signal` + `HttpClient` |
| PostBack / ViewState | Estado local con signals (nada de estado en servidor) |
| Evento `btnX_Click` (code-behind) | Método del componente que llama al service |
| `Page_Load` / `!IsPostBack` | `ngOnInit()` |
| Acceso a datos en code-behind | Endpoint REST en el controller/feature |
| `RequiredFieldValidator` | Reactive Forms + Validators **y** validación de servidor |
| `Response.Redirect` | `router.navigate([...])` |
| `Request.QueryString["id"]` | `route.snapshot.paramMap` |
| `Site.Master` | `AppComponent` (header + nav + `<router-outlet />`) |

- **Estado:** usa signals, no `BehaviorSubject`, salvo streams reales.
- **Tipado:** interfaces TypeScript en `TaskFlow.Web/src/app/models`. Nada de `any`.
- **HTTP:** todo acceso a datos pasa por un service con `HttpClient`. Los componentes nunca llaman a `HttpClient` directamente.
- **Sin lógica de negocio en el front:** las reglas de negocio viven en el API (validación / `409`).

## 4. Convenciones de código

- Nombres de dominio en español (`Tareas`, `Proyectos`), código/técnica en inglés.
- Componentes standalone (sin NgModules). Control flow `@if`/`@for` (sin `CommonModule`).
- Un feature folder por área: `features/tasks/`, `features/projects/`, etc.
- DTOs del API = interfaces del front (mismos campos, camelCase).
- Backend: DTOs como `record`, `Results.Problem`/`ValidationProblem`, `AsNoTracking()` en lecturas.
- Commits pequeños: una pantalla = un commit/PR.

## 5. Flujo por pantalla

Para cada pantalla sigue SIEMPRE estos pasos y **muéstrame el plan antes de escribir código**:

1. Leer el `.aspx` y su code-behind en `legacy/`.
2. Identificar: datos que carga, acciones (botones), validaciones y **reglas de negocio ocultas**.
3. Definir el **contrato REST** (GET para cargar, POST/PUT/DELETE para acciones; códigos HTTP).
4. Generar la **entidad** (`Domain/`) + `DbSet`, los **DTOs** y **validadores** en `TaskFlow.Api/Features`.
5. Generar los **endpoints** y registrarlos en `Program.cs`.
6. Generar la **interfaz del modelo** en `TaskFlow.Web/src/app/models`.
7. Generar el **service** Angular.
8. Generar el **componente standalone** + template, la **ruta lazy** y el **enlace** en la nav.
9. Escribir pruebas: endpoint (`TaskFlow.Tests`) y componente (`.spec.ts`).
10. Verificar que compila: `dotnet build`, `dotnet test` y `ng build`.

Atajos de Copilot: `/extraer-contrato` (paso 1–3) y `/migrar-pantalla` (paso 4–10).

## 6. Definición de "terminado" (Definition of Done)

Una pantalla está migrada cuando:
- [ ] El endpoint responde con datos reales (EF InMemory con seed, o mock documentado).
- [ ] El componente carga y renderiza sin errores de consola.
- [ ] Las acciones (guardar/editar/eliminar) funcionan contra el API.
- [ ] Cada **regla de negocio rescatada** del legacy tiene un test que pasa.
- [ ] `dotnet build`, `dotnet test` y `ng build` corren sin errores.
- [ ] La **checklist de paridad** contra la pantalla legacy está OK.

## 7. Cómo pedirme el trabajo (prompts plantilla)

**Migrar una pantalla:**
```
Migra la pantalla legacy/Tareas.aspx.
Sigue el "Flujo por pantalla" del CLAUDE.md. Muéstrame el plan antes de escribir código.
```

**Migrar varias con patrón ya claro:**
```
Migra estas pantallas siguiendo EXACTAMENTE el patrón de Tareas:
legacy/Editar.aspx, legacy/Proyectos.aspx. Usa un subagente por pantalla.
```

**Verificar:**
```
Corre dotnet build, dotnet test y ng build. Arregla lo que falle y resume los cambios.
```

## 8. Inventario de pantallas

| # | Pantalla (`legacy/`) | Estado | Notas |
|---|----------------------|--------|-------|
| 1 | `Tareas.aspx`   | ✅ Hecho | Piloto — `features/tasks/task-list` + `TaskEndpoints`; reglas 409/400 con test |
| 2 | `Editar.aspx`   | ✅ Hecho | Piloto — `features/tasks/task-form` (alta/edición) sobre el mismo recurso Tasks |
| 3 | `Proyectos.aspx`| ✅ Hecho | `features/projects/project-list` + `ProjectEndpoints`; regla "nombre único" → 409 con test |

> Referencia: pantallas 1–2 en la rama `feat/migrar-tareas`; pantalla 3 en `feat/migrar-proyectos` (incluye las tres).

Leyenda: ⬜ Pendiente · 🟡 En progreso · ✅ Hecho. **Actualiza esta tabla al terminar cada pantalla.**

## 9. Primer paso sugerido

Empieza SIEMPRE por la pantalla piloto **`Tareas.aspx`** (listado) y luego **`Editar.aspx`**
(formulario). Con ellas fijamos el patrón; el resto se migra copiándolo.

Reglas de negocio a rescatar del piloto (deben acabar como validación/`409` + test):
- No se puede **eliminar** una tarea con estado `Done`.
- No se puede **editar** una tarea `Done`.
- La **fecha de vencimiento** no puede estar en el pasado.
- El **título** es obligatorio (máx. 120 caracteres).
