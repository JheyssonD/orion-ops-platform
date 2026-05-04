using Xunit;
using Orion.Domain.Aggregates.Users;
using System;

namespace Orion.Tests.Domain;

public class UserTests
{
    [Fact]
    public void Create_WithPlantId_ShouldSetProperties()
    {
        // Arrange
        var email = "admin@planta.com";
        var passwordHash = "hashed_pass";
        var plantId = Guid.NewGuid();
        var roleId = Guid.NewGuid();

        // Act
        var user = User.Create(email, passwordHash, plantId, roleId);

        // Assert
        Assert.Equal(email, user.Email);
        Assert.Equal(plantId, user.PlantId);
        Assert.True(user.IsActive);
    }

    [Fact]
    public void SystemAdmin_ShouldHaveNullPlantId_Conceptually()
    {
        // Note: Our current architecture uses Guid.Empty or a specific flag for SystemAdmin
        // Let's verify how it's implemented in the aggregate
        var plantId = Guid.Empty; // SystemAdmin context
        var user = User.Create("system@orion.com", "hash", plantId, Guid.NewGuid());

        Assert.Equal(Guid.Empty, user.PlantId);
    }
}
