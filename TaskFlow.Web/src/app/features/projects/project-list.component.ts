import { Component, inject, signal, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ProjectService } from '../../services/project.service';
import { ProjectListItem } from '../../models/project.model';

// Reemplaza Proyectos.aspx: Repeater → @for sobre signal, alta rápida (btnCrear_Click) → método
// crear() que llama al service; la regla "nombre único" la enforcea el API (409) y se muestra inline.
@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [FormsModule],
  template: `
    <h2>Proyectos</h2>

    @if (error()) {
      <p class="error">{{ error() }}</p>
    }

    <div class="alta">
      <input [(ngModel)]="nombre" name="nombre" placeholder="Nombre del proyecto"
             (keyup.enter)="crear()" maxlength="100" />
      <button (click)="crear()" [disabled]="saving() || !nombre.trim()">Crear</button>
    </div>

    @if (loading()) {
      <p>Cargando…</p>
    } @else if (projects().length === 0) {
      <p class="vacio">No hay proyectos.</p>
    } @else {
      <ul class="lista">
        @for (p of projects(); track p.id) {
          <li>
            <strong>{{ p.name }}</strong>
            <span class="tareas">{{ p.taskCount }} tareas</span>
            <button class="link" (click)="eliminar(p)">Eliminar</button>
          </li>
        }
      </ul>
    }
  `,
  styles: [`
    .alta { display: flex; gap: 8px; margin: 12px 0; }
    .lista { list-style: none; padding: 0; }
    .lista li { display: flex; align-items: center; gap: 12px; padding: 8px 0; border-bottom: 1px solid #e5e7eb; }
    .tareas { color: #6b7280; font-size: 0.9em; }
    .link { margin-left: auto; background: none; border: none; color: #b91c1c; cursor: pointer; }
    .vacio { color: #6b7280; }
    .error { color: #b91c1c; }
  `],
})
export class ProjectListComponent implements OnInit {
  private projectService = inject(ProjectService);

  projects = signal<ProjectListItem[]>([]);
  nombre = '';
  loading = signal(false);
  saving = signal(false);
  error = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.projectService.list().subscribe({
      next: items => { this.projects.set(items); this.loading.set(false); },
      error: () => { this.error.set('No se pudieron cargar los proyectos.'); this.loading.set(false); },
    });
  }

  crear(): void {
    const name = this.nombre.trim();
    if (!name || this.saving()) return;

    this.saving.set(true);
    this.error.set(null);
    this.projectService.create({ name }).subscribe({
      next: () => { this.nombre = ''; this.saving.set(false); this.load(); },
      error: (e: HttpErrorResponse) => {
        this.saving.set(false);
        // Regla rescatada: nombre único → 409 con mensaje específico.
        this.error.set(e.status === 409
          ? (e.error?.detail ?? 'Ya existe un proyecto con ese nombre.')
          : 'No se pudo crear el proyecto.');
      },
    });
  }

  eliminar(project: ProjectListItem): void {
    if (!confirm(`¿Eliminar "${project.name}"?`)) return;
    this.projectService.remove(project.id).subscribe({
      next: () => this.projects.update(list => list.filter(p => p.id !== project.id)),
      error: () => this.error.set('No se pudo eliminar el proyecto.'),
    });
  }
}
