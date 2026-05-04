using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Plants;
using Orion.Infrastructure.Persistence;
using Orion.Api.Features.Commands.Plants.CreatePlant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Plants;

public class CreatePlantHandlerTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public CreatePlantHandlerTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "CreatePlantTest_" + Guid.NewGuid())
            .Options;
        
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
        _clockMock.Setup(c => c.UtcNow).Returns(DateTime.UtcNow);
    }

    [Fact]
    public async Task Handle_HappyPath_ShouldCreatePlant()
    {
        // Arrange
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreatePlantHandler(context);
        var command = new CreatePlantCommand("Planta Norte", "norte-01", new List<string> { "oee-dashboard" });

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var plant = await context.Plants.Include(p => p.Features).FirstOrDefaultAsync(p => p.Identifier == "norte-01");
        Assert.NotNull(plant);
        Assert.Equal("Planta Norte", plant.Name);
        Assert.Single(plant.Features);
        Assert.Equal("oee-dashboard", plant.Features.First().FeatureId);
    }

    [Fact]
    public async Task Handle_DuplicateIdentifier_ShouldFail()
    {
        // Arrange
        using (var setupContext = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var existingPlant = Plant.Create("Existente", "dup-01");
            setupContext.Plants.Add(existingPlant);
            await setupContext.SaveChangesAsync();
        }

        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreatePlantHandler(context);
        var command = new CreatePlantCommand("Nueva", "dup-01", new List<string>());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Error.Message);
    }

    [Fact]
    public async Task Handle_EmptyName_ShouldFail()
    {
        // Arrange
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreatePlantHandler(context);
        var command = new CreatePlantCommand("", "valid-id", new List<string>());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Name is required", result.Error.Message);
    }
}
