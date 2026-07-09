# /legacy — ASP.NET Web Forms (SOLO LECTURA)

Código original de TaskFlow en **ASP.NET Web Forms**. Es el **punto de partida** de la
migración: se lee para entender la intención y se **reimplementa** en `TaskFlow.Api` +
`TaskFlow.Web`. No se ejecuta ni se modifica (salvo, en un proyecto real, para rutear
hacia la nueva SPA — Strangler Fig).

> ⚠️ Web Forms es **.NET Framework (solo Windows)**: **no compila ni corre en macOS/.NET 10**.
> Aquí sirve exclusivamente como material de referencia para que Copilot y tú lo analicen.

## Pantallas

| Archivo | Qué es | Rol en el workshop |
|---------|--------|--------------------|
| `Tareas.aspx` (+ `.cs`) | Lista con filtro por estado y borrado (GridView) | **Piloto** — fija el patrón |
| `Editar.aspx` (+ `.cs`) | Formulario alta/edición (validators, reglas) | **Piloto** — formulario |
| `Proyectos.aspx` (+ `.cs`) | Lista (Repeater) + alta rápida | Segunda pantalla, mismo patrón |
| `Site.Master` | Layout compartido | ❌ Muere → `AppComponent` |
| `Web.config` | Cadena de conexión `Db` | ❌ Muere → EF Core en el API |

## Cómo leer estos archivos

Cada bloque está anotado con su destino en la migración:

- `❌ MUERE` — artefacto de Web Forms sin equivalente (ViewState, `IsPostBack`, `AutoPostBack`, `DataBind`, Master Page).
- `⚙️ VA AL BACKEND` — acceso a datos y reglas de negocio → Minimal API + validación.
- `🅰️ VA A ANGULAR` — presentación e interacción → componente standalone + signals.

Empieza por `Tareas.aspx` siguiendo el **Flujo por pantalla** de [`../CLAUDE.md`](../CLAUDE.md).
