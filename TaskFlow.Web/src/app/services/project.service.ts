import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ProjectListItem, CreateProjectRequest } from '../models/project.model';

// Único punto de acceso a datos de Proyectos.
@Injectable({ providedIn: 'root' })
export class ProjectService {
  private http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/api/projects`;

  list(): Observable<ProjectListItem[]> {
    return this.http.get<ProjectListItem[]>(this.base);
  }

  create(req: CreateProjectRequest): Observable<{ id: number; name: string }> {
    return this.http.post<{ id: number; name: string }>(this.base, req);
  }

  remove(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
