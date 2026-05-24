using System.Net;
using Nutryon.IntegrationTests.Collections;

namespace Nutryon.IntegrationTests;

[Collection("Api collection")]
public class HealthChecksIntegrationTests
{
    private readonly HttpClient _client;

    public HealthChecksIntegrationTests(Fixtures.ApiWebApplicationFactory factory)
        => _client = factory.CreateClient();

    [Fact]
    public async Task GetHealthLive_EndpointExistente_DeveRetornarOk()
    {
        // Arrange

        // Act
        var response = await _client.GetAsync("/health/live");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
