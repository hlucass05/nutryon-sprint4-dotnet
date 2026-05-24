using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Nutryon.Api.Auth;
using Nutryon.Api.Middlewares;
using Nutryon.Api.Observability;
using Nutryon.Application;
using Nutryon.Application.Users;
using Nutryon.Domain.Abstractions;
using Nutryon.Infrastructure.Persistence;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Nutryon.Infrastructure.Mongo;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var conn = builder.Configuration.GetConnectionString("NutryonDb");
var serviceName = "Nutryon.Api";

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", serviceName)
    .WriteTo.Console()
    .WriteTo.File("logs/nutryon-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Cole apenas o token JWT (sem a palavra Bearer)."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddTransient<ErrorHandlerMiddleware>();
builder.Services.AddTransient<CorrelationIdMiddleware>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();

if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<NutryonDbContext>(options =>
        options.UseInMemoryDatabase("NutryonIntegrationTests"));

    builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
    builder.Services.AddScoped<IRefeicaoRepository, RefeicaoRepository>();
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
}
else
{
    builder.Services.AddInfrastructure(conn);
}

builder.Services.AddApplicationServices();

builder.Services.AddMongo(builder.Configuration);

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<UsuarioCreateDto>();

builder.Services
    .AddAuthentication(ApiKeyAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationHandler.SchemeName,
        _ => { });

builder.Services.AddSingleton<Nutryon.Api.Auth.JwtTokenService>();

builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        var chave = builder.Configuration["Jwt:Key"] ?? "chave-super-secreta-nutryon-sprint4-1234567890";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "Nutryon.Api",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "Nutryon.Client",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chave))
        };
    });

builder.Services.AddAuthorization();

var healthChecks = builder.Services.AddHealthChecks();
healthChecks.AddCheck<ExternalServiceHealthCheck>("external_service", tags: ["ready"]);

if (!builder.Environment.IsEnvironment("Testing") && !string.IsNullOrWhiteSpace(conn))
{
    healthChecks.AddOracle(conn, name: "oracle", tags: ["ready"]);
}

builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService(serviceName))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddEntityFrameworkCoreInstrumentation()
        .AddConsoleExporter())
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()
        .AddMeter("Microsoft.AspNetCore.Hosting", "Microsoft.AspNetCore.Server.Kestrel")
        .AddConsoleExporter());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NutryonDbContext>();
    if (db.Database.IsRelational())
    {
        db.Database.EnsureCreated();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ErrorHandlerMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health/live", () =>
{
    return Results.Ok(new
    {
        status = "Healthy"
    });
});

app.MapGet("/health/ready", async (HealthCheckService healthCheckService) =>
{
    var report = await healthCheckService.CheckHealthAsync(check => check.Tags.Contains("ready"));

    var result = new
    {
        status = report.Status.ToString(),
        checks = report.Entries.Select(entry => new
        {
            name = entry.Key,
            status = entry.Value.Status.ToString(),
            description = entry.Value.Description
        })
    };

    return report.Status == HealthStatus.Healthy
        ? Results.Ok(result)
        : Results.Json(result, statusCode: 503);
});

app.MapGet("/", () => Results.Ok(new { api = "Nutryon", status = "ok" }));

app.Run();

public partial class Program;