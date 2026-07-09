namespace TaskFlow.Api.Domain;

// Entidad de dominio. Reemplaza la tabla `Projects` que Proyectos.aspx consultaba por SQL directo.
// El conteo de tareas (TaskCount del legacy) se calcula en la query, no se guarda aquí.
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
