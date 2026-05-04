using NetArchTest.Rules;
using Xunit;
using System.Reflection;
using Orion.Domain.Common;

namespace Orion.Tests;

public class ArchitectureTests
{
    private const string DomainNamespace = "Orion.Domain";
    private const string InfrastructureNamespace = "Orion.Infrastructure";
    private const string ApiNamespace = "Orion.Api";

    [Fact]
    public void Domain_Should_Not_HaveDependencyOnOtherProjects()
    {
        // Arrange
        var assembly = typeof(Result).Assembly;

        var otherProjects = new[]
        {
            InfrastructureNamespace,
            ApiNamespace
        };

        // Act
        var result = Types
            .InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOnAll(otherProjects)
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Infrastructure_Should_Not_HaveDependencyOnApi()
    {
        // Arrange
        var assembly = Assembly.Load(InfrastructureNamespace);

        // Act
        var result = Types
            .InAssembly(assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful);
    }
}
