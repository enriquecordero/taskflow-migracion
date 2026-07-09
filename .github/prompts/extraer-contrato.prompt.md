---
description: Analiza una pantalla ASP legacy y produce el contrato de API + clasificación de responsabilidades para migrarla.
argument-hint: aspx=<ruta-al-.aspx>
agent: asp-analyzer
---

# Extraer contrato de: ${input:aspx:ruta-al-.aspx}

Analiza la pantalla legacy en **${input:aspx}** (y su code-behind `.aspx.cs` asociado) para preparar su migración a Angular 19 + .NET 10 Minimal API.

Produce, en este orden:

1. **Clasificación de responsabilidades** — tabla `Bloque | MUERE / VA AL BACKEND / VA A ANGULAR | Destino concreto`.
2. **Reglas de negocio detectadas** — cada regla oculta en el code-behind, dónde estaba y cómo se expone en la API (400 `ValidationProblem` / 409 `Problem`).
3. **Contrato de API** — endpoints REST (verbo, ruta, query params), forma del JSON de request/response y códigos HTTP.
4. **Checklist de paridad** — casillas verificables derivadas del comportamiento legacy.

No edites ningún archivo: la entrega es un informe. Si alguna regla es ambigua, márcala como "a confirmar con negocio".

Sigue las reglas de `migracion.instructions.md` y las convenciones del proyecto.
