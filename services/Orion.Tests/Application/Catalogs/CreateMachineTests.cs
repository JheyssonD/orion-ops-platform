using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Catalogs.Machines;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Infrastructure.Persistence;
using Orion.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Catalogs;

public class CreateMachineTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public CreateMachineTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "CreateMachineTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldCreateMachine()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);

        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var workCenter = WorkCenter.Create(plantId, "Centro CNC");
        context.WorkCenters.Add(workCenter);
        await context.SaveChangesAsync();

        var handler = new CreateMachineHandler(context);
        var command = new CreateMachineCommand("Torno CNC #1", "CNC-01", workCenter.Id);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var machine = await context.Machines.FirstOrDefaultAsync(m => m.Id == result.Value);
        Assert.NotNull(machine);
        Assert.Equal("Torno CNC #1", machine.Name);
        Assert.Equal("CNC-01", machine.Code);
        Assert.Equal(workCenter.Id, machine.WorkCenterId);
        Assert.Equal(plantId, machine.PlantId);
    }

    [Theory]
    [InlineData("", "CODE-1", "00000000-0000-0000-0000-000000000001")]
    [InlineData("Name", "", "00000000-0000-0000-0000-000000000001")]
    [InlineData("Name", "CODE-1", "00000000-0000-0000-0000-000000000000")]
    public async Task Handle_WithInvalidData_ShouldReturnFailure(string name, string code, string workCenterIdStr)
    {
        // Arrange
        var workCenterId = Guid.Parse(workCenterIdStr);
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateMachineHandler(context);
        var command = new CreateMachineCommand(name, code, workCenterId);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }
}
