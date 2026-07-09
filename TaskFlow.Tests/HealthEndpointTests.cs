using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskFlow.Tests;

// Prueba de humo del esqueleto: confirma que el API arranca y responde.
// Al migrar cada pantalla añades sus propios *EndpointsTests.cs siguiendo este patrón
// (WebApplicationFactory<Program> + xUnit + FluentAssertions).
public class HealthEndpointTests
{
    [Fact]
    public async Task Health_Get_DevuelveOk()
    {
        // Arrange
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
