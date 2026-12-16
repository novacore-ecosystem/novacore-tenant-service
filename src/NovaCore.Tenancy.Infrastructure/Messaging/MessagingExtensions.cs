using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.BuildingBlock.Messaging.Kafka;
using NovaCore.BuildingBlock.Messaging.Kafka.Configuration;
using NovaCore.BuildingBlock.Messaging.Mongo;
using NovaCore.BuildingBlock.Messaging.Mongo.Configuration;
using NovaCore.BuildingBlock.Messaging.Outbox;
using NovaCore.BuildingBlock.Messaging.Outbox.Configuration;
using NovaCore.BuildingBlock.Persistence.Ef.AuditOutbox;

namespace NovaCore.Tenancy.Infrastructure.Messaging;

internal static class MessagingExtensions
{
    private const string _outboxSection = "Outbox";

    /// <summary>
    /// Registers Kafka and the Mongo-backed outbox that feeds it
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="serviceName">Service name</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName)
    {
        var kafka = configuration
            .GetSection("Kafka")
            .Get<KafkaOptions>() ?? new();
        var outbox = configuration
            .GetSection(_outboxSection)
            .Get<OutboxOptions>() ?? new();
        var mongo = configuration
            .GetSection(MongoSettings.Section)
            .Get<MongoSettings>() ?? new();
        var mongoConnectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");

        outbox.TopicPrefix = serviceName;

        services.AddKafkaMessaging(serviceName, kafka);
        services.AddMongoOutbox(new MongoOutboxOptions
        {
            Database = new MongoClient(mongoConnectionString).GetDatabase(mongo.Database),
        });
        services.AddOutbox(outbox);
        services.AddAuditOutbox();

        return services;
    }
}
