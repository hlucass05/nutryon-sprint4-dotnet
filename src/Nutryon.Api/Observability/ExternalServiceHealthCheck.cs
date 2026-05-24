using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Nutryon.Api.Observability;

public class ExternalServiceHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public ExternalServiceHealthCheck(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        => (_httpClientFactory, _configuration) = (httpClientFactory, configuration);

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var url = _configuration["ExternalServices:OracleWebsite"];
        if (string.IsNullOrWhiteSpace(url))
        {
            return HealthCheckResult.Healthy("Nenhum serviço externo configurado.");
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(5);

            using var response = await client.GetAsync(url, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                return HealthCheckResult.Healthy($"Serviço externo disponível: {url}");
            }

            return HealthCheckResult.Unhealthy($"Serviço externo retornou status {(int)response.StatusCode}.");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Falha ao acessar o serviço externo.", ex);
        }
    }
}
