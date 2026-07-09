// Espejo de los DTOs de TaskFlow.Api/Features/Tasks. Mismos campos, camelCase.

export type TaskStatus = 'Todo' | 'InProgress' | 'Done';
export type TaskPriority = 'Low' | 'Medium' | 'High';

export interface TaskListItem {
  id: number;
  title: string;
  priority: TaskPriority;
  status: TaskStatus;
  dueDate: string | null; // ISO date (yyyy-MM-dd) o null
}

export interface TaskDetail {
  id: number;
  title: string;
  description: string | null;
  status: TaskStatus;
  priority: TaskPriority;
  dueDate: string | null;
  projectId: number | null;
}

export interface CreateTaskRequest {
  title: string;
  description: string | null;
  priority: TaskPriority;
  dueDate: string | null;
  projectId: number | null;
}

export interface UpdateTaskRequest {
  title: string;
  description: string | null;
  status: TaskStatus;
  priority: TaskPriority;
  dueDate: string | null;
  projectId: number | null;
}

export const STATUS_LABELS: Record<TaskStatus, string> = {
  Todo: 'Pendiente',
  InProgress: 'En progreso',
  Done: 'Completada',
};

export const PRIORITY_LABELS: Record<TaskPriority, string> = {
  Low: 'Baja',
  Medium: 'Media',
  High: 'Alta',
};
