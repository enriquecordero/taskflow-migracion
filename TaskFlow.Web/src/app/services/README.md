# services

Servicios `{ providedIn: 'root' }` con `HttpClient` y `environment.apiUrl`.
Todo acceso a datos pasa por aquí; los componentes nunca llaman a `HttpClient` directo.
Ejemplo: `task.service.ts`.
