using MediatR;
using System;

namespace Orion.Domain.Common;

public interface ITenantEntity
{
    Guid TenantId { get; }
}

public abstract class Entity
{
    public Guid Id { get; protected set; }

    protected Entity(Guid id)
    {
        Id = id;
    }

    protected Entity() { }
}

public abstract class BaseEntity : Entity, ITenantEntity
{
    protected BaseEntity(Guid id, Guid tenantId) : base(id)
    {
        TenantId = tenantId;
        CreatedAt = DateTime.UtcNow;
    }

    protected BaseEntity() { }

    public Guid TenantId { get; protected set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; protected set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    
    // Optimistic Concurrency Control
    public byte[] RowVersion { get; protected set; } = Array.Empty<byte>();
}

public abstract class AggregateRoot : BaseEntity
{
    private readonly List<IDomainEvent> _domainEvents = new();

    protected AggregateRoot(Guid id, Guid tenantId) : base(id, tenantId) { }
    protected AggregateRoot() { }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

public interface IDomainEvent : INotification { }
