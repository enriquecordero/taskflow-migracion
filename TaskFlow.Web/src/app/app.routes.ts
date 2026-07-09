import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./home.component').then(m => m.HomeComponent)
  },
  // ──────────────────────────────────────────────────────────────────────────
  // PUNTO DE EXTENSIÓN DE LA MIGRACIÓN
  // Cada pantalla migrada añade su ruta con lazy loading (loadComponent). Ejemplo:
  //
  //   {
  //     path: 'tasks',
  //     loadComponent: () =>
  //       import('./features/tasks/task-list.component').then(m => m.TaskListComponent)
  //   },
  //   {
  //     path: 'tasks/:id',
  //     loadComponent: () =>
  //       import('./features/tasks/task-form.component').then(m => m.TaskFormComponent)
  //   },
  // ──────────────────────────────────────────────────────────────────────────
];
