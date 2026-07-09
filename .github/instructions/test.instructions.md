---
applyTo: "**/*Tests*.cs,**/*Test.cs"
---

# Convenciones de tests

- Framework: xUnit + FluentAssertions.
- Patrón Arrange-Act-Assert con comentarios `// Arrange`, `// Act`, `// Assert`.
- Tests de integración con `WebApplicationFactory<Program>`.
- Aísla la BD InMemory por test: `UseInMemoryDatabase($"TaskFlow-{Guid.NewGuid()}")`.
- Nombres descriptivos: `Metodo_Escenario_ResultadoEsperado`.