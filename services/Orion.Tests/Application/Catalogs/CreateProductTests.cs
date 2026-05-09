using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Catalogs.Products;
using Orion.Domain.Abstractions;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Catalogs;

public class CreateProductTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public CreateProductTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "CreateProductTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldCreateProduct()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateProductHandler(context);
        var command = new CreateProductCommand("Motor AC", "MOT-001");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == result.Value);
        Assert.NotNull(product);
        Assert.Equal("Motor AC", product.Name);
        Assert.Equal("MOT-001", product.Sku);
        Assert.Equal(plantId, product.PlantId);
    }

    [Theory]
    [InlineData("", "SKU-1")]
    [InlineData("Name", "")]
    public async Task Handle_WithInvalidData_ShouldReturnFailure(string name, string sku)
    {
        // Arrange
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateProductHandler(context);
        var command = new CreateProductCommand(name, sku);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }
}
