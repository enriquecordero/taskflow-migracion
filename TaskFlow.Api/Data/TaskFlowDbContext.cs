using Microsoft.EntityFrameworkCore;

namespace TaskFlow.Api.Data;

// Contexto EF Core del workshop. Empieza VACÍO a propósito.
//
// Al migrar una pantalla, añade aquí el DbSet de su entidad de dominio, por ejemplo:
//
//     public DbSet<TaskItem> Tasks => Set<TaskItem>();
//     public DbSet<Project> Projects => Set<Project>();
//
// Las entidades viven en `Domain/`. Recuerda: la entidad NUNCA cruza el HTTP; sólo el DTO.
public class TaskFlowDbContext(DbContextOptions<TaskFlowDbContext> options) : DbContext(options)
{
}
