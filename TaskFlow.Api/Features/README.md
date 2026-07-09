# Features

Una carpeta por recurso migrado. Cada una agrupa endpoints + DTOs + validadores:

```
Features/Tasks/
  TaskEndpoints.cs    # MapGroup("/api/tasks") con CRUD
  TaskDto.cs          # records: TaskResponse, CreateTaskRequest, ...
  TaskValidators.cs   # FluentValidation (incluye reglas rescatadas del legacy)
```

Regístralos en `Program.cs` (`app.MapTaskEndpoints();`).
