using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Plants;
using Orion.Domain.Aggregates.Users;
using Orion.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Infrastructure;

public class IsolationTests
{
    [Fact]
    public async Task DbContext_ShouldFilterDataByPlantId()
    {
        // Arrange
        var plantA = Guid.NewGuid();
        var plantB = Guid.NewGuid();

        var plantProviderMock = new Mock<IPlantProvider>();
        plantProviderMock.Setup(p => p.PlantId).Returns(plantA);

        var options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "IsolationTest_" + Guid.NewGuid())
            .Options;

        var clockMock = new Mock<IClock>();
        clockMock.Setup(c => c.UtcNow).Returns(DateTime.UtcNow);

        using (var context = new OrionDbContext(options, plantProviderMock.Object, clockMock.Object))
        {
            // Seed data for both plants
            var roleA = Role.Create(plantA, "Role A");
            var roleB = Role.Create(plantB, "Role B");
            
            context.Roles.AddRange(roleA, roleB);
            await context.SaveChangesAsync();
        }

        // Act & Assert
        using (var context = new OrionDbContext(options, plantProviderMock.Object, clockMock.Object))
        {
            var visibleRoles = await context.Roles.ToListAsync();

            // Should only see roles from plantA
            Assert.Single(visibleRoles);
            Assert.Equal(plantA, visibleRoles.First().PlantId);
        }
    }
}
