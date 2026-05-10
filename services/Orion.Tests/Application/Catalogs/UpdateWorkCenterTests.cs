using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Catalogs.WorkCenters;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Catalogs;

public class UpdateWorkCenterTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public UpdateWorkCenterTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "UpdateWorkCenterTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldUpdateWorkCenter()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        
        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var wc = WorkCenter.Create(plantId, "Original", "Desc");
            context.WorkCenters.Add(wc);
            await context.SaveChangesAsync();

            var handler = new UpdateWorkCenterHandler(context);
            var command = new UpdateWorkCenterCommand(wc.Id, "Updated Name", "Updated Desc");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            var updated = await context.WorkCenters.FindAsync(wc.Id);
            Assert.Equal("Updated Name", updated.Name);
            Assert.Equal("Updated Desc", updated.Description);
        }
    }

    [Fact]
    public async Task Handle_FromDifferentPlant_ShouldReturnFailure()
    {
        // Arrange
        var plant1 = Guid.NewGuid();
        var plant2 = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plant2); // User in Plant 2
        
        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var wc = WorkCenter.Create(plant1, "Plant 1 WC", ""); // WC belongs to Plant 1
            context.WorkCenters.Add(wc);
            await context.SaveChangesAsync();

            var handler = new UpdateWorkCenterHandler(context);
            var command = new UpdateWorkCenterCommand(wc.Id, "Hacked", "");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsFailure);
        }
    }
}
