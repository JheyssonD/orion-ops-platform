using Orion.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Orion.Domain.Aggregates.Plants;

public class Plant : Entity
{
    private readonly List<PlantFeature> _features = new();

    private Plant(Guid id, string name, string identifier) : base(id)
    {
        Name = name;
        Identifier = identifier;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    private Plant() { } // EF Core

    public string Name { get; private set; } = null!;
    public string Identifier { get; private set; } = null!; // Slugs like 'planta-monterrey'
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<PlantFeature> Features => _features.AsReadOnly();

    public static Plant Create(string name, string identifier)
    {
        return new Plant(Guid.NewGuid(), name, identifier);
    }

    public void AddFeature(string featureId)
    {
        if (!_features.Any(f => f.FeatureId == featureId))
        {
            _features.Add(PlantFeature.Create(Id, featureId));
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

    public void SyncFeatures(IEnumerable<string> featureIds)
    {
        // 1. Remove features not in the new list
        var toRemove = _features.Where(f => !featureIds.Contains(f.FeatureId)).ToList();
        foreach (var feature in toRemove) _features.Remove(feature);

        // 2. Add new features
        foreach (var featureId in featureIds)
        {
            if (!_features.Any(f => f.FeatureId == featureId))
            {
                _features.Add(PlantFeature.Create(Id, featureId));
            }
        }
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}

public class PlantFeature : BaseEntity
{
    private PlantFeature(Guid id, Guid plantId, string featureId) : base(id, plantId)
    {
        FeatureId = featureId;
    }

    private PlantFeature() { }

    public string FeatureId { get; private set; } = null!;

    public static PlantFeature Create(Guid plantId, string featureId)
    {
        return new PlantFeature(Guid.NewGuid(), plantId, featureId);
    }
}
