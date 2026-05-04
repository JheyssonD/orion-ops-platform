using Orion.Domain.Aggregates.Plants;
using System;
using System.Linq;
using Xunit;

namespace Orion.Tests.Domain;

public class PlantTests
{
    [Fact]
    public void Create_ShouldInitializeCorrectly()
    {
        // Arrange
        var name = "Planta Monterrey";
        var identifier = "mty-01";

        // Act
        var plant = Plant.Create(name, identifier);

        // Assert
        Assert.NotEqual(Guid.Empty, plant.Id);
        Assert.Equal(name, plant.Name);
        Assert.Equal(identifier, plant.Identifier);
        Assert.True(plant.IsActive);
        Assert.Empty(plant.Features);
    }

    [Fact]
    public void AddFeature_ShouldAddFeatureIfNotExist()
    {
        // Arrange
        var plant = Plant.Create("Test", "test");
        var featureId = "oee-dashboard";

        // Act
        plant.AddFeature(featureId);

        // Assert
        Assert.Single(plant.Features);
        Assert.Equal(featureId, plant.Features.First().FeatureId);
    }

    [Fact]
    public void AddFeature_ShouldNotDuplicateFeature()
    {
        // Arrange
        var plant = Plant.Create("Test", "test");
        var featureId = "oee-dashboard";

        // Act
        plant.AddFeature(featureId);
        plant.AddFeature(featureId);

        // Assert
        Assert.Single(plant.Features);
    }

    [Fact]
    public void RemoveFeature_ShouldRemoveFeatureIfExist()
    {
        // Arrange
        var plant = Plant.Create("Test", "test");
        var featureId = "oee-dashboard";
        plant.AddFeature(featureId);

        // Act
        plant.RemoveFeature(featureId);

        // Assert
        Assert.Empty(plant.Features);
    }
}
