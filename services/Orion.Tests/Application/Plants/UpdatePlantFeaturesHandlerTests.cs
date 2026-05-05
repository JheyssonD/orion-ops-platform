using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Commands.Plants.UpdatePlantFeatures;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Plants;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Plants;

public class UpdatePlantFeaturesHandlerTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public UpdatePlantFeaturesHandlerTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "UpdateFeaturesTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_SystemAdmin_CanSyncFeatures()
    {
        // Arrange
        var plantId = Guid.Empty;
        var targetPlantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId); // SystemAdmin
        
        using (var arrangeContext = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var plant = Plant.Create("Test Plant", "test");
            plant.AddFeature("old-feature");
            arrangeContext.Plants.Add(plant);
            await arrangeContext.SaveChangesAsync();
            targetPlantId = plant.Id;
        }

        // Act
        using (var actContext = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var handler = new UpdatePlantFeaturesHandler(actContext, _plantProviderMock.Object);
            var newFeatures = new List<string> { "new-feature-1", "new-feature-2" };
            var command = new UpdatePlantFeaturesCommand(targetPlantId, newFeatures);
            
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
        }

        // Verify
        using (var verifyContext = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var updatedPlant = await verifyContext.Plants.Include(p => p.Features).FirstAsync(p => p.Id == targetPlantId);
            Assert.Equal(2, updatedPlant.Features.Count);
            Assert.Contains(updatedPlant.Features, f => f.FeatureId == "new-feature-1");
            Assert.Contains(updatedPlant.Features, f => f.FeatureId == "new-feature-2");
            Assert.DoesNotContain(updatedPlant.Features, f => f.FeatureId == "old-feature");
        }
    }

    [Fact]
    public async Task Handle_NonSystemAdmin_ReturnsUnauthorized()
    {
        // Arrange
        _plantProviderMock.Setup(p => p.PlantId).Returns(Guid.NewGuid()); // Normal user
        
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new UpdatePlantFeaturesHandler(context, _plantProviderMock.Object);
        var command = new UpdatePlantFeaturesCommand(Guid.NewGuid(), new List<string>());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Plant.UnauthorizedFeatureUpdate", result.Error.Code);
    }
}
