import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  TaskListItem, TaskDetail, CreateTaskRequest, UpdateTaskRequest, TaskStatus,
} from '../models/task.model';

// Único punto de acceso a datos de Tareas. Los componentes nunca usan HttpClient directo.
@Injectable({ providedIn: 'root' })
export class TaskService {
  private http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/api/tasks`;

  list(status?: TaskStatus): Observable<TaskListItem[]> {
    const url = status ? `${this.base}?status=${status}` : this.base;
    return this.http.get<TaskListItem[]>(url);
  }

  get(id: number): Observable<TaskDetail> {
    return this.http.get<TaskDetail>(`${this.base}/${id}`);
  }

  create(req: CreateTaskRequest): Observable<TaskDetail> {
    return this.http.post<TaskDetail>(this.base, req);
  }

  update(id: number, req: UpdateTaskRequest): Observable<TaskDetail> {
    return this.http.put<TaskDetail>(`${this.base}/${id}`, req);
  }

  remove(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
