# features

Componentes standalone por recurso migrado. Ejemplo tras migrar Tareas:

```
features/tasks/
  task-list.component.ts    # lista (reemplaza el GridView)
  task-form.component.ts    # formulario (reemplaza Editar.aspx)
```

Usa signals, `@if`/`@for`, `inject()`. Sin `CommonModule`, sin NgModules.
