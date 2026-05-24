using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Nutryon.Domain.Abstractions;

namespace Nutryon.Infrastructure.Mongo;

public static class MongoDependencyInjection
{
    public static IServiceCollection AddMongo(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = new MongoSettings();
        configuration.GetSection("Mongo").Bind(settings);

        services.AddSingleton(settings);

        services.AddSingleton<IMongoClient>(_ => new MongoClient(settings.ConnectionString));

        services.AddSingleton<IMongoDatabase>(sp =>
            sp.GetRequiredService<IMongoClient>().GetDatabase(settings.Database));

        services.AddScoped<IRefeicaoLogRepository, RefeicaoLogRepository>();

        return services;
    }
}
