using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Catalogs.WorkCenters;
using Orion.Domain.Abstractions;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Catalogs;

public class CreateWorkCenterTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public CreateWorkCenterTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "CreateWorkCenterTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldCreateWorkCenter()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(plantId);
        
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateWorkCenterHandler(context);
        var command = new CreateWorkCenterCommand("Mecanizado", "Área de tornos y fresadoras");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var workCenter = await context.WorkCenters.FirstOrDefaultAsync(w => w.Id == result.Value);
        Assert.NotNull(workCenter);
        Assert.Equal("Mecanizado", workCenter.Name);
        Assert.Equal("Área de tornos y fresadoras", workCenter.Description);
        Assert.Equal(plantId, workCenter.PlantId);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task Handle_WithInvalidName_ShouldReturnFailure(string name)
    {
        // Arrange
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateWorkCenterHandler(context);
        var command = new CreateWorkCenterCommand(name, "Description");

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }
}
