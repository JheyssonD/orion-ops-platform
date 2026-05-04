using Microsoft.EntityFrameworkCore;

namespace Orion.Api.Shared.Persistence;

public class OrionDbContext : DbContext
{
    public OrionDbContext(DbContextOptions<OrionDbContext> options)
        : base(options)
    {
    }

    // Aquí irán los DbSets

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar configuraciones automáticamente
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrionDbContext).Assembly);
    }
}