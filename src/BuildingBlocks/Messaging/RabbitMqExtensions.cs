using MassTransit;
using Microsoft.Extensions.Configuration;

namespace MicroShop.BuildingBlocks.Messaging;

public static class RabbitMqExtensions
{
    /// <summary>
    /// Configures the RabbitMQ host using the "RabbitMq" configuration section.
    /// </summary>
    public static void ConfigureRabbitMqHost(this IRabbitMqBusFactoryConfigurator cfg, IConfiguration configuration)
    {
        var section = configuration.GetSection("RabbitMq");
        cfg.Host(
            section["Host"] ?? "localhost",
            section.GetValue<ushort>("Port", 5672),
            section["VirtualHost"] ?? "/",
            host =>
            {
                host.Username(section["Username"] ?? "guest");
                host.Password(section["Password"] ?? "guest");
            });
    }
}

