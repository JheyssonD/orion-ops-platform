using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Routing;
using Orion.Domain.Abstractions;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Routing;

public class CreateProcessTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public CreateProcessTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "CreateProcessTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_LinearProcess_ShouldSucceed()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateProcessHandler(context, _plantProviderMock.Object);
        
        var steps = new List<CreateProcessStepRequest>
        {
            new(10, Guid.NewGuid(), Guid.NewGuid(), 60, new List<int>()),
            new(20, Guid.NewGuid(), Guid.NewGuid(), 45, new List<int> { 10 }),
            new(30, Guid.NewGuid(), Guid.NewGuid(), 30, new List<int> { 20 })
        };
        
        var command = new CreateProcessCommand("Ruta Estándar", "RT-001", steps);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var process = await context.Processes.Include(p => p.Versions).ThenInclude(v => v.Steps)
            .FirstOrDefaultAsync(p => p.Id == result.Value);
        Assert.NotNull(process);
        Assert.Single(process.Versions);
        Assert.Equal(3, process.Versions.First().Steps.Count);
    }

    [Fact]
    public async Task Handle_CircularDependency_ShouldReturnFailure()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateProcessHandler(context, _plantProviderMock.Object);
        
        var steps = new List<CreateProcessStepRequest>
        {
            new(10, Guid.NewGuid(), Guid.NewGuid(), 60, new List<int> { 20 }), // A depends on B
            new(20, Guid.NewGuid(), Guid.NewGuid(), 60, new List<int> { 10 })  // B depends on A -> CYCLE!
        };
        
        var command = new CreateProcessCommand("Ruta Ciclo", "RT-CYCLE", steps);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Routing.CircularDependency", result.Error.Code);
    }

    [Fact]
    public async Task Handle_ComplexDAGProcess_ShouldSucceed()
    {
        // Scenario: 
        // 10, 20 (Independent starts)
        // 30 (Depends on 10 and 20) -> CONVERGENCE
        // 40, 50 (Both depend on 30) -> DIVERGENCE
        // 60 (Depends on 40 and 50)  -> CONVERGENCE FINAL
        
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateProcessHandler(context, _plantProviderMock.Object);
        
        var steps = new List<CreateProcessStepRequest>
        {
            new(10, Guid.NewGuid(), Guid.NewGuid(), 10, new()),
            new(20, Guid.NewGuid(), Guid.NewGuid(), 10, new()),
            new(30, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 10, 20 }),
            new(40, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 30 }),
            new(50, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 30 }),
            new(60, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 40, 50 })
        };
        
        var command = new CreateProcessCommand("Ruta Compleja DAG", "RT-DAG-001", steps);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_MultipleDependencies_ShouldSucceed()
    {
        // Scenario: Step 30 depends on both 10 and 20
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateProcessHandler(context, _plantProviderMock.Object);
        
        var steps = new List<CreateProcessStepRequest>
        {
            new(10, Guid.NewGuid(), Guid.NewGuid(), 10, new()),
            new(20, Guid.NewGuid(), Guid.NewGuid(), 10, new()),
            new(30, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 10, 20 })
        };
        
        var command = new CreateProcessCommand("Ruta Múltiples Dependencias", "RT-MULT-DEP", steps);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_MixedComplexScenario_ShouldSucceed()
    {
        // Scenario: 
        // 10 -> 20, 30 (Divergence)
        // 20, 30 -> 40 (Convergence)
        // 40 -> 50
        // 40 -> 60
        // 50, 60 -> 70 (Final Convergence)
        
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateProcessHandler(context, _plantProviderMock.Object);
        
        var steps = new List<CreateProcessStepRequest>
        {
            new(10, Guid.NewGuid(), Guid.NewGuid(), 5, new()),
            new(20, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 10 }),
            new(30, Guid.NewGuid(), Guid.NewGuid(), 15, new() { 10 }),
            new(40, Guid.NewGuid(), Guid.NewGuid(), 20, new() { 20, 30 }),
            new(50, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 40 }),
            new(60, Guid.NewGuid(), Guid.NewGuid(), 10, new() { 40 }),
            new(70, Guid.NewGuid(), Guid.NewGuid(), 5, new() { 50, 60 })
        };
        
        var command = new CreateProcessCommand("Escenario Mixto Complejo", "RT-MIXED-001", steps);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var process = await context.Processes.Include(p => p.Versions).ThenInclude(v => v.Steps)
            .FirstOrDefaultAsync(p => p.Id == result.Value);
        Assert.NotNull(process);
        Assert.Equal(7, process.Versions.First().Steps.Count);
    }
}
