using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Catalogs.Machines;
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

public class GetMachinesTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public GetMachinesTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "GetMachinesTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_ShouldOnlyReturnMachinesFromCurrentPlant()
    {
        // Arrange
        var currentPlantId = Guid.NewGuid();
        var otherPlantId = Guid.NewGuid();
        var workCenterId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(currentPlantId);

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var workCenter = WorkCenter.Create(currentPlantId, "WC1");
            context.WorkCenters.Add(workCenter);
            
            context.Machines.AddRange(new List<Machine>
            {
                Machine.Create(currentPlantId, "M1", "C1", workCenter.Id),
                Machine.Create(currentPlantId, "M2", "C2", workCenter.Id),
                Machine.Create(otherPlantId, "Other M", "OC1", workCenter.Id)
            });
            await context.SaveChangesAsync();
        }

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var handler = new GetMachinesHandler(context);
            var query = new GetMachinesQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Value.Count());
            Assert.All(result.Value, m => Assert.NotEqual("Other M", m.Name));
        }
    }
}
