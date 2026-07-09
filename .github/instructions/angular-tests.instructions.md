---
applyTo: "TaskFlow.Web/**/*.spec.ts"
---

# Convenciones de tests Angular

- Jasmine + Karma.
- `TestBed` con `provideHttpClientTesting`.
- `HttpTestingController` para verificar las llamadas HTTP.
- `fixture.detectChanges()` para disparar la detección de cambios.
