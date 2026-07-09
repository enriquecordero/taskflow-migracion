import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TaskListComponent } from './task-list.component';
import { environment } from '../../../environments/environment';
import { TaskListItem } from '../../models/task.model';

describe('TaskListComponent', () => {
  let httpMock: HttpTestingController;

  const tareas: TaskListItem[] = [
    { id: 1, title: 'Diseñar el API', priority: 'High', status: 'InProgress', dueDate: '2026-12-01' },
    { id: 2, title: 'Tarea lista', priority: 'Low', status: 'Done', dueDate: null },
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TaskListComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpMock.verify());

  it('carga las tareas desde el API en ngOnInit', () => {
    const fixture = TestBed.createComponent(TaskListComponent);
    fixture.detectChanges(); // dispara ngOnInit → GET

    const req = httpMock.expectOne(`${environment.apiUrl}/api/tasks`);
    expect(req.request.method).toBe('GET');
    req.flush(tareas);

    expect(fixture.componentInstance.tasks().length).toBe(2);
  });

  it('el filtro por estado (computed) sólo deja las que coinciden', () => {
    const fixture = TestBed.createComponent(TaskListComponent);
    fixture.detectChanges();
    httpMock.expectOne(`${environment.apiUrl}/api/tasks`).flush(tareas);

    fixture.componentInstance.onFilterChange('Done');

    expect(fixture.componentInstance.filtered().map(t => t.id)).toEqual([2]);
  });

  it('canDelete distingue tareas completadas de las que no (regla rescatada del legacy)', () => {
    const fixture = TestBed.createComponent(TaskListComponent);
    fixture.detectChanges();
    httpMock.expectOne(`${environment.apiUrl}/api/tasks`).flush(tareas);

    expect(fixture.componentInstance.canDelete(tareas[0])).toBeTrue();  // InProgress
    expect(fixture.componentInstance.canDelete(tareas[1])).toBeFalse(); // Done
  });

  it('remove() borra vía DELETE y saca la tarea de la signal (update optimista)', () => {
    spyOn(window, 'confirm').and.returnValue(true);
    const fixture = TestBed.createComponent(TaskListComponent);
    fixture.detectChanges();
    httpMock.expectOne(`${environment.apiUrl}/api/tasks`).flush(tareas);

    fixture.componentInstance.remove(tareas[0]);

    const del = httpMock.expectOne(`${environment.apiUrl}/api/tasks/1`);
    expect(del.request.method).toBe('DELETE');
    del.flush(null, { status: 204, statusText: 'No Content' });

    expect(fixture.componentInstance.tasks().map(t => t.id)).toEqual([2]);
  });
});
