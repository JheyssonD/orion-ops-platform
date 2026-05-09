using Orion.Domain.Aggregates.Catalogs;
using System;
using Xunit;

namespace Orion.Tests.Domain;

public class CatalogTests
{
    [Fact]
    public void CreateProduct_WithValidData_ShouldSucceed()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var name = "Motor Industrial AC";
        var sku = "MOT-AC-001";

        // Act
        var product = Product.Create(plantId, name, sku);

        // Assert
        Assert.Equal(name, product.Name);
        Assert.Equal(sku, product.Sku);
        Assert.Equal(plantId, product.PlantId);
        Assert.NotEqual(Guid.Empty, product.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreateProduct_WithInvalidName_ShouldThrowException(string invalidName)
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var sku = "MOT-AC-001";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Product.Create(plantId, invalidName, sku));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreateProduct_WithInvalidSku_ShouldThrowException(string invalidSku)
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var name = "Motor Industrial AC";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Product.Create(plantId, name, invalidSku));
    }
}
