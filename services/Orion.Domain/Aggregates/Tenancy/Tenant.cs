using Orion.Domain.Common;
using System;
using System.Collections.Generic;

namespace Orion.Domain.Aggregates.Tenancy;

public class Tenant : Entity
{
    private readonly List<TenantFeature> _features = new();

    private Tenant(Guid id, string name, string identifier) : base(id)
    {
        Name = name;
        Identifier = identifier;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    private Tenant() { } // EF Core

    public string Name { get; private set; } = null!;
    public string Identifier { get; private set; } = null!; // Slugs like 'planta-monterrey'
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<TenantFeature> Features => _features.AsReadOnly();

    public static Tenant Create(string name, string identifier)
    {
        return new Tenant(Guid.NewGuid(), name, identifier);
    }

    public void AddFeature(string featureId)
    {
        if (!_features.Any(f => f.FeatureId == featureId))
        {
            _features.Add(TenantFeature.Create(Id, featureId));
        }
    }

    public void RemoveFeature(string featureId)
    {
        var feature = _features.FirstOrDefault(f => f.FeatureId == featureId);
        if (feature != null)
        {
            _features.Remove(feature);
        }
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}

public class TenantFeature : BaseEntity
{
    private TenantFeature(Guid id, Guid tenantId, string featureId) : base(id, tenantId)
    {
        FeatureId = featureId;
    }

    private TenantFeature() { }

    public string FeatureId { get; private set; } = null!;

    public static TenantFeature Create(Guid tenantId, string featureId)
    {
        return new TenantFeature(Guid.NewGuid(), tenantId, featureId);
    }
}
