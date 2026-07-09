// Espejo de los DTOs de TaskFlow.Api/Features/Projects.

export interface ProjectListItem {
  id: number;
  name: string;
  taskCount: number;
}

export interface CreateProjectRequest {
  name: string;
}
