using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Domain.Aggregates.Production;
using Orion.Domain.Aggregates.Routing;
using Orion.Domain.Aggregates.Plants;
using Orion.Domain.Aggregates.Users;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence.Idempotency;
using Orion.Infrastructure.Persistence.Outbox;
using System.Linq.Expressions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Orion.Infrastructure.Persistence;

public class OrionDbContext : DbContext
{
    protected IPlantProvider PlantProvider { get; }
    private readonly IClock _clock;

    public OrionDbContext(
        DbContextOptions<OrionDbContext> options, 
        IPlantProvider plantProvider,
        IClock clock)
        : base(options)
    {
        PlantProvider = plantProvider;
        _clock = clock;
    }

    public DbSet<Plant> Plants => Set<Plant>();
    public DbSet<PlantFeature> PlantFeatures => Set<PlantFeature>();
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

    // Infrastructure
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // 1. Convert Domain Events to Outbox Messages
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
                var outboxMessage = new OutboxMessage
                {
                    Id = Guid.NewGuid(),
                    Type = domainEvent.GetType().Name,
                    Content = JsonConvert.SerializeObject(domainEvent, new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.All
                    }),
                    CreatedAtUtc = _clock.UtcNow
                };
                await OutboxMessages.AddAsync(outboxMessage, cancellationToken);
            }
        }

        // 2. Multi-tenancy and Auditing
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.PlantId == Guid.Empty)
                {
                    // PlantId is usually set in constructor, but can be enforced here
                }
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply Multi-tenancy and Soft Delete Global Query Filter
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(IPlantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                
                var plantProperty = Expression.Property(parameter, nameof(IPlantEntity.PlantId));
                var plantProvider = Expression.Property(Expression.Constant(this), nameof(PlantProvider));
                var plantIdValue = Expression.Property(plantProvider, nameof(IPlantProvider.PlantId));
                
                // (PlantProvider.PlantId == Guid.Empty) || (e.PlantId == PlantProvider.PlantId)
                var emptyGuid = Expression.Constant(Guid.Empty);
                var isSystemAdmin = Expression.Equal(plantIdValue, emptyGuid);
                var isSamePlant = Expression.Equal(plantProperty, plantIdValue);
                var plantFilter = Expression.OrElse(isSystemAdmin, isSamePlant);

                var isActiveProperty = Expression.Property(parameter, nameof(BaseEntity.IsActive));
                var isActiveConstant = Expression.Constant(true);
                var isActiveFilter = Expression.Equal(isActiveProperty, isActiveConstant);

                var combinedBody = Expression.AndAlso(plantFilter, isActiveFilter);
                var lambda = Expression.Lambda(combinedBody, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }

            // Configure RowVersion for Concurrency (Skip for InMemory tests)
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType) && 
                Database.ProviderName != "Microsoft.EntityFrameworkCore.InMemory")
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(BaseEntity.RowVersion))
                    .IsRowVersion();
            }
        }

        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        
        modelBuilder.Entity<IdempotencyKey>().HasKey(k => new { k.Key, k.PlantId });

        // Plant - Features Relationship (Orphan Deletion)
        modelBuilder.Entity<Plant>()
            .HasMany(p => p.Features)
            .WithOne()
            .HasForeignKey(f => f.PlantId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
