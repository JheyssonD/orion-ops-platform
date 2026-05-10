using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Catalogs.Products;
using Orion.Domain.Abstractions;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using Orion.Domain.Aggregates.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Catalogs;

public class GetProductsTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public GetProductsTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "GetProductsTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_ShouldOnlyReturnProductsFromCurrentPlant()
    {
        // Arrange
        var currentPlantId = Guid.NewGuid();
        var otherPlantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(currentPlantId);

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            context.Products.AddRange(new List<Product>
            {
                Product.Create(currentPlantId, "P1", "SKU1"),
                Product.Create(currentPlantId, "P2", "SKU2"),
                Product.Create(otherPlantId, "Other P", "OSKU")
            });
            await context.SaveChangesAsync();
        }

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var handler = new GetProductsHandler(context);
            var query = new GetProductsQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Value.Count());
            Assert.All(result.Value, p => Assert.NotEqual("Other P", p.Name));
        }
    }
}
