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
using Microsoft.AspNetCore.Http;
using System.Linq.Expressions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Orion.Infrastructure.Persistence;

public class OrionDbContext : DbContext
{
    private readonly IClock _clock;

    public OrionDbContext(
        DbContextOptions<OrionDbContext> options, 
        IClock clock)
        : base(options)
    {
        _clock = clock;
    }

    public Guid CurrentPlantId 
    {
        get 
        {
            var httpContext = new HttpContextAccessor().HttpContext;
            var claims = httpContext?.User?.Claims;
            var plantIdClaim = claims?.FirstOrDefault(c => c.Type == "plant_id" || c.Type == "tenant_id")?.Value;

            if (Guid.TryParse(plantIdClaim, out var plantId)) return plantId;

            var plantIdHeader = httpContext?.Request.Headers["X-Plant-Id"].ToString();
            if (Guid.TryParse(plantIdHeader, out var headerPlantId)) return headerPlantId;

            return Guid.Empty;
        }
    }

    public DbSet<Plant> Plants => Set<Plant>();
    public DbSet<PlantFeature> PlantFeatures => Set<PlantFeature>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    
    public DbSet<WorkCenter> WorkCenters => Set<WorkCenter>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Operation> Operations => Set<Operation>();

    public DbSet<Process> Processes => Set<Process>();
    public DbSet<ProcessVersion> ProcessVersions => Set<ProcessVersion>();
    public DbSet<ProcessStep> ProcessSteps => Set<ProcessStep>();

    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<OrderOperation> OrderOperations => Set<OrderOperation>();
    public DbSet<DefectCode> DefectCodes => Set<DefectCode>();
    public DbSet<ScrapReport> ScrapReports => Set<ScrapReport>();
    public DbSet<DowntimeReason> DowntimeReasons => Set<DowntimeReason>();
    public DbSet<DowntimeEvent> DowntimeEvents => Set<DowntimeEvent>();
    public DbSet<Alert> Alerts => Set<Alert>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IdempotencyKey> IdempotencyKeys => Set<IdempotencyKey>();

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

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Applying Global Query Filters manually to avoid circular dependencies in model building
        modelBuilder.Entity<User>().HasQueryFilter(e => (CurrentPlantId == Guid.Empty || e.PlantId == CurrentPlantId) && e.IsActive);
        modelBuilder.Entity<Role>().HasQueryFilter(e => (CurrentPlantId == Guid.Empty || e.PlantId == CurrentPlantId) && e.IsActive);
        modelBuilder.Entity<Permission>().HasQueryFilter(e => (CurrentPlantId == Guid.Empty || e.PlantId == CurrentPlantId) && e.IsActive);
        modelBuilder.Entity<PlantFeature>().HasQueryFilter(e => (CurrentPlantId == Guid.Empty || e.PlantId == CurrentPlantId) && e.IsActive);

        // Core Configuration
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<IdempotencyKey>().HasKey(k => new { k.Key, k.PlantId });

        modelBuilder.Entity<Plant>()
            .HasMany(p => p.Features)
            .WithOne()
            .HasForeignKey(f => f.PlantId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // Concurrency token for SQL Server
        if (Database.ProviderName != "Microsoft.EntityFrameworkCore.InMemory")
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.RowVersion))
                        .IsRowVersion();
                }
            }
        }
    }
}
