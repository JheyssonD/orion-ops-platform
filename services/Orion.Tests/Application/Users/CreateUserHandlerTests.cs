using Microsoft.EntityFrameworkCore;
using Moq;
using Orion.Api.Features.Users.CreateUser;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Users;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Orion.Tests.Application.Users;

public class CreateUserHandlerTests
{
    private readonly DbContextOptions<OrionDbContext> _options;
    private readonly Mock<IPlantProvider> _plantProviderMock;
    private readonly Mock<IClock> _clockMock;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;

    public CreateUserHandlerTests()
    {
        _options = new DbContextOptionsBuilder<OrionDbContext>()
            .UseInMemoryDatabase(databaseName: "CreateUserTest_" + Guid.NewGuid())
            .Options;
        
        _plantProviderMock = new Mock<IPlantProvider>();
        _clockMock = new Mock<IClock>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        
        _passwordHasherMock.Setup(x => x.Hash(It.IsAny<string>())).Returns("hashed_pass");
    }

    [Fact]
    public async Task Handle_SystemAdmin_CanCreateUserInAnyPlant()
    {
        // Arrange
        _plantProviderMock.Setup(p => p.PlantId).Returns(Guid.Empty); // System Admin
        
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateUserHandler(context, _passwordHasherMock.Object, _plantProviderMock.Object);
        
        var targetPlantId = Guid.NewGuid();
        var command = new CreateUserCommand("new@user.com", "pass123", targetPlantId, Guid.NewGuid());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == "new@user.com");
        Assert.NotNull(user);
        Assert.Equal(targetPlantId, user.PlantId);
    }

    [Fact]
    public async Task Handle_PlantAdmin_CannotCreateUserInOtherPlant()
    {
        // Arrange
        var adminPlantId = Guid.NewGuid();
        var otherPlantId = Guid.NewGuid();
        _plantProviderMock.Setup(p => p.PlantId).Returns(adminPlantId); // Plant Admin context
        
        using var context = new OrionDbContext(_options, _plantProviderMock.Object, _clockMock.Object);
        var handler = new CreateUserHandler(context, _passwordHasherMock.Object, _plantProviderMock.Object);
        
        var command = new CreateUserCommand("hacker@user.com", "pass123", otherPlantId, Guid.NewGuid());

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("User.UnauthorizedPlantAccess", result.Error.Code);
    }
}
