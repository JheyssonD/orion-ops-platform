using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Production;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Production;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Production;

public class ProductionFeatureTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public ProductionFeatureTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "ProductionFeaturesTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task GetOrders_ShouldFilterByPlantId()
    {
        // Arrange
        var plantA = Guid.NewGuid();
        var plantB = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantA);

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            context.ProductionOrders.Add(ProductionOrder.Create(plantA, "ORD-A", Guid.NewGuid(), 100, DateTime.UtcNow));
            context.ProductionOrders.Add(ProductionOrder.Create(plantB, "ORD-B", Guid.NewGuid(), 50, DateTime.UtcNow));
            await context.SaveChangesAsync();
        }

        // Act
        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var handler = new GetOrdersHandler(context, _plantProviderMock.Object);
            var result = await handler.Handle(new GetOrdersQuery(), CancellationToken.None);

            // Assert
            Assert.Single(result);
            Assert.Equal("ORD-A", result[0].OrderNumber);
        }
    }

    [Fact]
    public async Task CancelOrder_ShouldChangeStateToCancelled()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var orderId = Guid.Empty;
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var order = ProductionOrder.Create(plantId, "ORD-1", Guid.NewGuid(), 100, DateTime.UtcNow);
            context.ProductionOrders.Add(order);
            await context.SaveChangesAsync();
            orderId = order.Id;
        }

        // Act
        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var handler = new CancelOrderHandler(context);
            var result = await handler.Handle(new CancelOrderCommand(orderId), CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            var cancelledOrder = await context.ProductionOrders.FindAsync(orderId);
            Assert.Equal(OrderState.Cancelled, cancelledOrder.State);
        }
    }

    [Fact]
    public async Task ReleaseOrder_ShouldChangeStateToReleased()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var orderId = Guid.Empty;
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var order = ProductionOrder.Create(plantId, "ORD-R", Guid.NewGuid(), 100, DateTime.UtcNow);
            context.ProductionOrders.Add(order);
            await context.SaveChangesAsync();
            orderId = order.Id;
        }

        // Act
        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var handler = new ReleaseOrderHandler(context);
            var result = await handler.Handle(new ReleaseOrderCommand(orderId), CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            var releasedOrder = await context.ProductionOrders.FindAsync(orderId);
            Assert.Equal(OrderState.Released, releasedOrder.State);
        }
    }
}
