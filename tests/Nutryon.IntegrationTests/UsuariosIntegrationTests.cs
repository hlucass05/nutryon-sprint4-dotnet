using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Nutryon.IntegrationTests.Collections;
using Nutryon.IntegrationTests.Fixtures;
using Nutryon.IntegrationTests.Helpers;
using Nutryon.Infrastructure.Persistence;

namespace Nutryon.IntegrationTests;

[Collection("Api collection")]
public class UsuariosIntegrationTests
{
    private readonly ApiWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public UsuariosIntegrationTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NutryonDbContext>();
        TestDataSeeder.SeedUsuarios(db);
    }

    [Fact]
    public async Task PostUsuarios_DadosValidos_DeveRetornarCreated()
    {
        // Arrange
        var payload = new { nomeUsuario = "Novo Usuário", email = "novo@fiap.com" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/usuarios", payload);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task PostUsuarios_EmailDuplicado_DeveRetornarConflict()
    {
        // Arrange
        var payload = new { nomeUsuario = "Duplicado", email = "seed@fiap.com" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/usuarios", payload);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetDiagnosticsSecure_SemApiKey_DeveRetornarUnauthorized()
    {
        // Arrange

        // Act
        var response = await _client.GetAsync("/api/diagnostics/secure");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetDiagnosticsSecure_ComApiKeyValida_DeveRetornarOk()
    {
        // Arrange
        _client.DefaultRequestHeaders.Remove("X-API-KEY");
        _client.DefaultRequestHeaders.Add("X-API-KEY", "nutryon-sprint3-key");

        // Act
        var response = await _client.GetAsync("/api/diagnostics/secure");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
