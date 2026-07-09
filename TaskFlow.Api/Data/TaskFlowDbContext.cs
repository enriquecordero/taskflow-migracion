using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Domain;

namespace TaskFlow.Api.Data;

// Al migrar cada pantalla se añade aquí el DbSet de su entidad.
// Recuerda: la entidad NUNCA cruza el HTTP; sólo el DTO.
public class TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Project> Projects => Set<Project>();
}
