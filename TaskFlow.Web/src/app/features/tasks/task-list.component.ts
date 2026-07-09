import { Component, computed, inject, signal, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TaskService } from '../../services/task.service';
import {
  TaskListItem, TaskStatus, STATUS_LABELS, PRIORITY_LABELS,
} from '../../models/task.model';

// Reemplaza Tareas.aspx: GridView → @for sobre signal, DropDownList AutoPostBack → <select>
// + computed (filtrado en cliente), gvTareas_RowCommand → método delete().
@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [RouterLink],
  template: `
    <div class="header">
      <h2>Tareas</h2>
      <a routerLink="/tasks/new" class="btn">+ Nueva tarea</a>
    </div>

    @if (error()) {
      <p class="error">{{ error() }}</p>
    }

    <div class="filtro">
      Estado:
      <select (change)="onFilterChange($any($event.target).value)">
        <option value="">Todos</option>
        <option value="Todo">Pendiente</option>
        <option value="InProgress">En progreso</option>
        <option value="Done">Completada</option>
      </select>
    </div>

    @if (loading()) {
      <p>Cargando…</p>
    } @else if (filtered().length === 0) {
      <p class="vacio">No hay tareas.</p>
    } @else {
      <table class="grid">
        <thead>
          <tr><th>Título</th><th>Prioridad</th><th>Estado</th><th>Vence</th><th></th></tr>
        </thead>
        <tbody>
          @for (t of filtered(); track t.id) {
            <tr>
              <td><a [routerLink]="['/tasks', t.id, 'edit']">{{ t.title }}</a></td>
              <td>{{ priorityLabel(t.priority) }}</td>
              <td>{{ statusLabel(t.status) }}</td>
              <td>{{ formatDate(t.dueDate) }}</td>
              <td>
                <button (click)="remove(t)" [disabled]="!canDelete(t)"
                        [title]="canDelete(t) ? '' : 'No se puede eliminar una tarea completada.'">
                  Eliminar
                </button>
              </td>
            </tr>
          }
        </tbody>
      </table>
    }
  `,
  styles: [`
    .header { display: flex; align-items: center; justify-content: space-between; }
    .btn { text-decoration: none; background: #4f46e5; color: white; padding: 6px 12px; border-radius: 4px; }
    .filtro { margin: 12px 0; }
    table.grid { width: 100%; border-collapse: collapse; }
    .grid th, .grid td { text-align: left; padding: 8px; border-bottom: 1px solid #e5e7eb; }
    .vacio { color: #6b7280; }
    .error { color: #b91c1c; }
    button[disabled] { opacity: 0.4; cursor: not-allowed; }
  `],
})
export class TaskListComponent implements OnInit {
  private taskService = inject(TaskService);

  tasks = signal<TaskListItem[]>([]);
  filterStatus = signal<TaskStatus | ''>('');
  loading = signal(false);
  error = signal<string | null>(null);

  // Filtro en cliente: reemplaza el postback del DropDownList.
  filtered = computed(() => {
    const status = this.filterStatus();
    const all = this.tasks();
    return status ? all.filter(t => t.status === status) : all;
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.taskService.list().subscribe({
      next: items => { this.tasks.set(items); this.loading.set(false); },
      error: () => { this.error.set('No se pudieron cargar las tareas.'); this.loading.set(false); },
    });
  }

  onFilterChange(value: string): void {
    this.filterStatus.set(value as TaskStatus | '');
  }

  // Regla rescatada: no se puede eliminar una tarea completada (también validada en el API con 409).
  canDelete(task: TaskListItem): boolean {
    return task.status !== 'Done';
  }

  remove(task: TaskListItem): void {
    if (!this.canDelete(task)) return;
    if (!confirm(`¿Eliminar "${task.title}"?`)) return;
    this.taskService.remove(task.id).subscribe({
      // Update optimista de la signal: reemplaza el rebind completo del GridView.
      next: () => this.tasks.update(list => list.filter(t => t.id !== task.id)),
      error: () => this.error.set('No se pudo eliminar la tarea.'),
    });
  }

  statusLabel(s: TaskStatus): string { return STATUS_LABELS[s]; }
  priorityLabel(p: TaskListItem['priority']): string { return PRIORITY_LABELS[p]; }

  formatDate(iso: string | null): string {
    if (!iso) return '';
    const [y, m, d] = iso.split('-');
    return `${d}/${m}/${y}`; // dd/MM/yyyy, igual que el DataFormatString del GridView
  }
}
