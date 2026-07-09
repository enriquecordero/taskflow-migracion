import { Component, inject, signal, OnInit } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { TaskService } from '../../services/task.service';
import { TaskPriority, TaskStatus } from '../../models/task.model';

// Reemplaza Editar.aspx: RequiredFieldValidator → Validators.required (+ validación de servidor),
// Page_Load/!IsPostBack → ngOnInit, btnGuardar_Click → guardar(), Response.Redirect → router.navigate.
@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <h2>{{ id() ? 'Editar tarea' : 'Nueva tarea' }}</h2>

    @if (error()) {
      <p class="error">{{ error() }}</p>
    }

    <form [formGroup]="form" (ngSubmit)="guardar()">
      <div class="campo">
        <label>Título</label>
        <input formControlName="title" maxlength="120" />
        @if (form.controls.title.touched && form.controls.title.invalid) {
          <span class="error">El título es obligatorio (máx. 120).</span>
        }
      </div>

      <div class="campo">
        <label>Descripción</label>
        <textarea formControlName="description" rows="3"></textarea>
      </div>

      <div class="campo">
        <label>Prioridad</label>
        <select formControlName="priority">
          <option value="Low">Baja</option>
          <option value="Medium">Media</option>
          <option value="High">Alta</option>
        </select>
      </div>

      <div class="campo">
        <label>Vence</label>
        <input type="date" formControlName="dueDate" />
      </div>

      <button type="submit" [disabled]="saving() || form.disabled">Guardar</button>
      <a routerLink="/tasks">Cancelar</a>
    </form>
  `,
  styles: [`
    .campo { display: flex; flex-direction: column; max-width: 360px; margin-bottom: 12px; }
    label { font-weight: 600; margin-bottom: 4px; }
    .error { color: #b91c1c; }
    button { margin-right: 12px; }
  `],
})
export class TaskFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private taskService = inject(TaskService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  id = signal<number | null>(null);
  saving = signal(false);
  error = signal<string | null>(null);

  form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(120)]],
    description: [''],
    priority: ['Medium' as TaskPriority, Validators.required],
    dueDate: [''],
    // status sólo aplica en edición; se conserva el actual al guardar.
    status: ['Todo' as TaskStatus],
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (!idParam) return;

    const id = Number(idParam);
    this.id.set(id);
    this.taskService.get(id).subscribe({
      next: t => {
        this.form.patchValue({
          title: t.title,
          description: t.description ?? '',
          priority: t.priority,
          dueDate: t.dueDate ?? '',
          status: t.status,
        });
        // Regla rescatada: una tarea completada no puede editarse (el API también responde 409).
        if (t.status === 'Done') {
          this.form.disable();
          this.error.set('Una tarea completada no puede editarse.');
        }
      },
      error: () => this.error.set('No se pudo cargar la tarea.'),
    });
  }

  guardar(): void {
    // Una tarea Done tiene el form deshabilitado: no se envía nada (el API además responde 409).
    if (this.form.disabled) return;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.error.set(null);
    const v = this.form.getRawValue();
    const dueDate = v.dueDate ? v.dueDate : null;
    const id = this.id();

    const request$ = id
      ? this.taskService.update(id, {
          title: v.title, description: v.description || null,
          status: v.status, priority: v.priority, dueDate, projectId: null,
        })
      : this.taskService.create({
          title: v.title, description: v.description || null,
          priority: v.priority, dueDate, projectId: null,
        });

    request$.subscribe({
      next: () => this.router.navigate(['/tasks']), // Response.Redirect("Tareas.aspx")
      error: (e: HttpErrorResponse) => {
        this.saving.set(false);
        this.error.set(this.mensajeDeError(e));
      },
    });
  }

  private mensajeDeError(e: HttpErrorResponse): string {
    if (e.status === 409) return e.error?.detail ?? 'La operación no está permitida en el estado actual.';
    if (e.status === 400) return this.primerErrorDeValidacion(e) ?? 'Hay datos inválidos. Revisa el formulario.';
    return 'No se pudo guardar la tarea.';
  }

  // Surfacea el mensaje específico del ValidationProblem del API (p.ej. "La fecha de
  // vencimiento no puede estar en el pasado."), en vez de un genérico, igual que el legacy.
  private primerErrorDeValidacion(e: HttpErrorResponse): string | null {
    const errors = e.error?.errors as Record<string, string[]> | undefined;
    const primerCampo = errors && Object.values(errors).find(msgs => msgs?.length);
    return primerCampo?.[0] ?? e.error?.detail ?? e.error?.title ?? null;
  }
}
