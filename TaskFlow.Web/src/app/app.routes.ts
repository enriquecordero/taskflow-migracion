import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'tasks', pathMatch: 'full' },

  // Pantalla migrada: Tareas (lista + formulario). Lazy loading con loadComponent.
  {
    path: 'tasks',
    loadComponent: () =>
      import('./features/tasks/task-list.component').then(m => m.TaskListComponent),
  },
  {
    path: 'tasks/new',
    loadComponent: () =>
      import('./features/tasks/task-form.component').then(m => m.TaskFormComponent),
  },
  {
    path: 'tasks/:id/edit',
    loadComponent: () =>
      import('./features/tasks/task-form.component').then(m => m.TaskFormComponent),
  },

  // Pantalla migrada: Proyectos (desde legacy/Proyectos.aspx).
  {
    path: 'projects',
    loadComponent: () =>
      import('./features/projects/project-list.component').then(m => m.ProjectListComponent),
  },
];
