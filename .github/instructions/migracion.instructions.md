---
applyTo: "legacy/**,**/*.aspx,**/*.aspx.cs,**/*.ascx,**/*.ascx.cs,**/*.Master"
---

# Reglas al trabajar con código ASP legacy (migración)

> Este glob apunta a los archivos WebForms de origen en `legacy/`. El objetivo NO es mejorar el legacy, sino **extraer su intención** para reimplementarla en la arquitectura destino (`TaskFlow.Api` + `TaskFlow.Web`).

## Al analizar un archivo legacy

- Clasifica cada bloque en una de tres categorías y decláralo explícitamente:
  - **MUERE**: artefacto WebForms sin equivalente (ViewState, `IsPostBack`, `AutoPostBack`, `DataBind`, Master Pages, `runat="server"`).
  - **VA AL BACKEND**: acceso a datos (`SqlConnection`, `SqlDataAdapter`, SQL inline) y reglas de negocio → Minimal API + validación.
  - **VA A ANGULAR**: presentación e interacción (controles, formato, navegación).
- Identifica **reglas de negocio ocultas** en el code-behind (validaciones, restricciones tipo "no borrar completada", "nombre único") y propónlas como reglas explícitas de la API (`ValidationProblem` 400 / `Problem` 409).

## Al reimplementar

- **No traduzcas control por control.** Reconstruye la responsabilidad en la capa correcta.
- Un `GridView`/`Repeater` → tabla o lista con `@for (x of items(); track x.id)` sobre una `signal`.
- Un `DropDownList AutoPostBack` → `<select>` + `signal` + `computed()` (filtrado en cliente) o query param del API si el volumen lo exige.
- `RequiredFieldValidator` y similares → validadores de Reactive Forms **y** validación de servidor (doble capa).
- `Response.Redirect` → `router.navigate([...])`. `Request.QueryString["id"]` → `route.snapshot.paramMap`.

## Prohibido

- Modificar la lógica del `.aspx`/`.aspx.cs` para "arreglarlo" en su sitio: se reimplementa, no se parchea.
- Migrar una pantalla sin antes definir su **contrato de API** y su **checklist de paridad**.
- Dar por migrada una pantalla cuya regla de negocio no esté cubierta por un test en `TaskFlow.Tests`.
