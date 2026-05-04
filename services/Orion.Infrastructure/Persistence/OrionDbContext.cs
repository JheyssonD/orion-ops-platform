using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Domain.Aggregates.Production;
using Orion.Domain.Aggregates.Routing;
using Orion.Domain.Aggregates.Users;
using Orion.Domain.Common;
using System.Linq.Expressions;

namespace Orion.Infrastructure.Persistence;

public class OrionDbContext : DbContext
{
    protected ITenantProvider TenantProvider { get; }
    private readonly IMediator _mediator;

    public OrionDbContext(
        DbContextOptions<OrionDbContext> options, 
        ITenantProvider tenantProvider, 
        IMediator mediator)
        : base(options)
    {
        TenantProvider = tenantProvider;
        _mediator = mediator;
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEntities = ChangeTracker.Entries<AggregateRoot>()
            .Select(x => x.Entity)
            .Where(x => x.DomainEvents.Any())
            .ToList();

        foreach (var entity in domainEntities)
        {
            var events = entity.DomainEvents.ToList();
            entity.ClearDomainEvents();
            foreach (var domainEvent in events)
            {
                await _mediator.Publish(domainEvent, cancellationToken);
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    
    // Industrial Catalogs
    public DbSet<WorkCenter> WorkCenters => Set<WorkCenter>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Operation> Operations => Set<Operation>();

    // Routing
    public DbSet<Process> Processes => Set<Process>();
    public DbSet<ProcessVersion> ProcessVersions => Set<ProcessVersion>();
    public DbSet<ProcessStep> ProcessSteps => Set<ProcessStep>();

    // Production
    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<OrderOperation> OrderOperations => Set<OrderOperation>();
    public DbSet<DefectCode> DefectCodes => Set<DefectCode>();
    public DbSet<ScrapReport> ScrapReports => Set<ScrapReport>();
    public DbSet<DowntimeReason> DowntimeReasons => Set<DowntimeReason>();
    public DbSet<DowntimeEvent> DowntimeEvents => Set<DowntimeEvent>();
    public DbSet<Alert> Alerts => Set<Alert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply Multi-tenancy and Soft Delete Global Query Filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                
                // e.TenantId == _tenantProvider.TenantId
                var tenantProperty = Expression.Property(parameter, nameof(ITenantEntity.TenantId));
                var tenantProvider = Expression.Property(Expression.Constant(this), nameof(TenantProvider));
                var tenantIdValue = Expression.Property(tenantProvider, nameof(ITenantProvider.TenantId));
                var tenantFilter = Expression.Equal(tenantProperty, tenantIdValue);

                // && e.IsActive == true
                var isActiveProperty = Expression.Property(parameter, nameof(BaseEntity.IsActive));
                var isActiveConstant = Expression.Constant(true);
                var isActiveFilter = Expression.Equal(isActiveProperty, isActiveConstant);

                var combinedBody = Expression.AndAlso(tenantFilter, isActiveFilter);
                var lambda = Expression.Lambda(combinedBody, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }

        // Additional configurations (indexes, etc.)
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
    }
}
