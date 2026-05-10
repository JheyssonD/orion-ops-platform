using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Catalogs.WorkCenters;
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

public class GetWorkCentersTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;

    public GetWorkCentersTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "GetWorkCentersTest_" + Guid.NewGuid())
            .Options;
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
    }

    [Fact]
    public async Task Handle_ShouldOnlyReturnWorkCentersFromCurrentPlant()
    {
        // Arrange
        var currentPlantId = Guid.NewGuid();
        var otherPlantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(currentPlantId);

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            context.WorkCenters.AddRange(new List<WorkCenter>
            {
                WorkCenter.Create(currentPlantId, "WC1"),
                WorkCenter.Create(currentPlantId, "WC2"),
                WorkCenter.Create(otherPlantId, "Other WC")
            });
            await context.SaveChangesAsync();
        }

        using (var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object))
        {
            var handler = new GetWorkCentersHandler(context);
            var query = new GetWorkCentersQuery();

            // Act
            var result = await handler.Handle(query, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Value.Count());
            Assert.All(result.Value, wc => Assert.NotEqual("Other WC", wc.Name));
        }
    }
}
