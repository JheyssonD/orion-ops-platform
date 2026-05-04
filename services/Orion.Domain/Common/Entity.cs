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
}

public abstract class AggregateRoot : BaseEntity
{
    protected AggregateRoot(Guid id, Guid tenantId) : base(id, tenantId) { }
    protected AggregateRoot() { }
}
