---
name: analisis-legacy
description: Procedimiento para analizar una pantalla ASP.NET WebForms (.aspx/.aspx.cs) antes de migrarla a Angular + .NET. Úsalo cuando trabajes con código legacy, extraigas un contrato de API, o clasifiques responsabilidades de una pantalla heredada.
---

# Análisis de pantalla ASP legacy

## Cuándo usar

Cuando vas a migrar una pantalla WebForms: al leer un `.aspx`/`.aspx.cs`, al derivar su contrato de API, o al planear su reimplementación en Angular 19 + .NET 10.

## Procedimiento

1. **Lee ambos archivos**: el markup (`.aspx`) y el code-behind (`.aspx.cs`). Localiza también Master Page y user controls (`.ascx`) referenciados.
2. **Clasifica cada bloque** en una categoría:
   - **MUERE** — sin equivalente: `ViewState`, `IsPostBack`, `AutoPostBack`, `DataBind`, `runat="server"`, Master Pages.
   - **VA AL BACKEND** — datos y reglas: `SqlConnection`/`SqlDataAdapter`, SQL inline, validaciones y restricciones de negocio.
   - **VA A ANGULAR** — presentación e interacción: controles visuales, formato, navegación.
3. **Caza reglas ocultas**: recorre el code-behind buscando `if` que impiden acciones, validaciones manuales, o mensajes de error. Cada una es una regla de negocio que debe volverse explícita en la API.
4. **Deriva el contrato**: mapea cada acción de la pantalla a un endpoint REST (verbo + ruta + params + código HTTP).
5. **Redacta el checklist de paridad**: qué debe seguir viéndose/comportándose igual tras migrar.

## Checklist de responsabilidades (plantilla)

```
| Bloque legacy            | Categoría   | Destino                                   |
|--------------------------|-------------|-------------------------------------------|
| Page_Load / IsPostBack   | MUERE       | ngOnInit (ciclo de vida del componente)   |
| DropDownList AutoPostBack| MUERE→ANG   | <select> + signal + computed / query param|
| GridView + DataBind      | ANGULAR     | @for sobre signal<T[]>                     |
| SELECT ... FROM ...      | BACKEND     | GET /api/{recurso}?{filtro}               |
| INSERT / UPDATE          | BACKEND     | POST / PUT /api/{recurso}                  |
| DELETE + regla           | BACKEND     | DELETE /api/{recurso}/{id} (204 | 409)    |
| RequiredFieldValidator   | ANG+BACK    | Validators.required + ValidationProblem   |
| Response.Redirect        | ANGULAR     | router.navigate([...])                     |
```

## Mapa de códigos HTTP para reglas rescatadas

- Campo inválido / faltante → **400** `ValidationProblem`.
- Recurso inexistente → **404**.
- Acción bloqueada por estado (p. ej. "no borrar completada") → **409** `Problem`.

## Regla de oro

> No traduzcas control por control. Traduce **responsabilidades**: datos y reglas al backend, experiencia al frontend, y elimina los artefactos de WebForms.
