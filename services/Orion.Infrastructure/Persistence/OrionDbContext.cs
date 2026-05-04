using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Users;
using Orion.Domain.Common;
using System.Linq.Expressions;

namespace Orion.Infrastructure.Persistence;

public class OrionDbContext : DbContext
{
    protected ITenantProvider TenantProvider { get; }

    public OrionDbContext(DbContextOptions<OrionDbContext> options, ITenantProvider tenantProvider)
        : base(options)
    {
        TenantProvider = tenantProvider;
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply Multi-tenancy Global Query Filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(ITenantEntity.TenantId));
                var tenantId = Expression.Property(Expression.Constant(this), nameof(TenantProvider));
                var tenantIdValue = Expression.Property(tenantId, nameof(ITenantProvider.TenantId));
                
                var body = Expression.Equal(property, tenantIdValue);
                var lambda = Expression.Lambda(body, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }

        // Additional configurations (indexes, etc.)
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
    }
}
