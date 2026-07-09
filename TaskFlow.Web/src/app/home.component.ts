import { Component } from '@angular/core';

// Pantalla de bienvenida del esqueleto. Existe sólo para que la app arranque y compile
// antes de migrar nada. Puedes borrarla cuando la primera pantalla real esté migrada.
@Component({
  selector: 'app-home',
  standalone: true,
  template: `
    <section class="home">
      <h2>Punto de partida del workshop</h2>
      <p>
        Este es el esqueleto Angular 19. Todavía no hay pantallas de dominio:
        las vas a <strong>migrar desde <code>/legacy</code></strong> usando GitHub Copilot.
      </p>
      <ol>
        <li>Abre <code>legacy/Tareas.aspx</code> y su code-behind.</li>
        <li>Ejecuta <code>/extraer-contrato</code> para sacar el contrato de API.</li>
        <li>Ejecuta <code>/migrar-pantalla</code> para generar backend + frontend + tests.</li>
        <li>Registra la ruta en <code>app.routes.ts</code> y el enlace en <code>app.component.ts</code>.</li>
      </ol>
      <p class="hint">Guía completa: <code>CLAUDE.md</code> · Convenciones: <code>.github/</code></p>
    </section>
  `,
  styles: [`
    .home { max-width: 640px; }
    h2 { margin-top: 0; }
    code { background: #eef; padding: 1px 5px; border-radius: 4px; }
    .hint { color: #555; font-size: 0.9em; }
  `]
})
export class HomeComponent { }
