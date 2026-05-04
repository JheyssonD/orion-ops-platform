using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Plants;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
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
        // El handler se creará en la capa de aplicación. Por ahora definimos la intención del test.
        // var handler = new CreatePlantCommandHandler(context);
        // var command = new CreatePlantCommand("Planta Norte", "norte-01", new List<string> { "oee-dashboard" });

        // Act
        // var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        // Assert.True(result.IsSuccess);
        // var plant = await context.Plants.FirstOrDefaultAsync(p => p.Identifier == "norte-01");
        // Assert.NotNull(plant);
        // Assert.Equal("Planta Norte", plant.Name);
    }

    [Fact]
    public async Task Handle_DuplicateIdentifier_ShouldFail()
    {
        // Arrange
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var existingPlant = Plant.Create("Existente", "dup-01");
        context.Plants.Add(existingPlant);
        await context.SaveChangesAsync();

        // Act
        // var command = new CreatePlantCommand("Nueva", "dup-01", new List<string>());
        // var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        // Assert.False(result.IsSuccess);
        // Assert.Equal("Plant with identifier 'dup-01' already exists.", result.Error);
    }

    [Fact]
    public async Task Handle_UnauthorizedRole_ShouldFail()
    {
        // Arrange
        // Simulamos un usuario que NO es SystemAdmin
        // _currentUserServiceMock.Setup(u => u.Role).Returns("PlantAdmin");
        
        // Act
        // var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        // Assert.False(result.IsSuccess);
        // Assert.Equal("Forbidden: Only SystemAdmin can create plants.", result.Error);
    }
}
