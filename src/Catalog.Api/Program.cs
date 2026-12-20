using Carter;
using FluentValidation;
using Mapster;
using MassTransit;
using MediatR;
using MicroShop.BuildingBlocks.Behaviors;
using MicroShop.BuildingBlocks.Errors;
using MicroShop.BuildingBlocks.Messaging;
using MicroShop.BuildingBlocks.Persistence;
using MicroShop.Catalog.Api.Caching;
using MicroShop.Catalog.Api.Infrastructure;
using MicroShop.Catalog.Api.Messaging;
using MicroShop.Catalog.Api.Rpc;
using MicroShop.ServiceDefaults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddObservability("catalog-api");

// Connection settings are read lazily (inside factory delegates), so they always reflect the final configuration
// including environment variables and integration-test overrides.
builder.Services.AddDbContext<CatalogDbContext>((sp, options) =>
    options.UseNpgsql(sp.GetRequiredService<IConfiguration>().GetConnectionString("Postgres")));

builder.Services.AddStackExchangeRedisCache(_ => { });
builder.Services.AddOptions<RedisCacheOptions>().Configure<IConfiguration>((options, configuration) =>
{
    options.Configuration = configuration.GetConnectionString("Redis");
    options.InstanceName = "catalog:";
});
builder.Services.AddSingleton<ProductCache>();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblyContaining<Program>();
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));

    // MediatR 13+ is dual-licensed. Non-production use needs no key; for commercial production use set MediatR__LicenseKey.
    var licenseKey = builder.Configuration["MediatR:LicenseKey"];
    if (!string.IsNullOrWhiteSpace(licenseKey))
    {
        config.LicenseKey = licenseKey;
    }
});
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
TypeAdapterConfig.GlobalSettings.Scan(typeof(Program).Assembly);

builder.Services.AddCarter();
builder.Services.AddGrpc();
builder.Services.AddApiErrorHandling();

builder.Services.AddHealthChecks()
    .AddCheck<DbContextHealthCheck<CatalogDbContext>>("postgres", tags: ["ready"]);

builder.Services.AddMassTransit(bus =>
{
    // Every service needs its OWN queue for the same event; with a shared queue the services would compete for
    // messages instead of each receiving a copy. The prefix yields the queue name "catalog-order-placed".
    bus.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("catalog", includeNamespace: false));
    bus.AddConsumer<OrderPlacedConsumer>();

    bus.UsingRabbitMq((context, cfg) =>
    {
        cfg.ConfigureRabbitMqHost(context.GetRequiredService<IConfiguration>());
        cfg.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(1)));
        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

await app.EnsureDatabaseCreatedAsync<CatalogDbContext>();
if (app.Configuration.GetValue("Catalog:SeedData", true))
{
    await using var scope = app.Services.CreateAsyncScope();
    await CatalogSeeder.SeedAsync(scope.ServiceProvider.GetRequiredService<CatalogDbContext>());
}

app.UseExceptionHandler();
app.UseSerilogRequestLogging();

app.MapDefaultEndpoints();
app.MapCarter();
app.MapGrpcService<CatalogGrpcService>();

app.Run();

// Makes the entry point visible to WebApplicationFactory<Program> in the integration tests.
public partial class Program { }