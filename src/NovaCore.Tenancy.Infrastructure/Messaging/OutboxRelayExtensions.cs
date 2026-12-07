using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using NovaCore.BuildingBlock.Application.Abstractions.Outbox;
using NovaCore.BuildingBlock.Infrastructure.Messaging;

namespace NovaCore.Tenancy.Infrastructure.Messaging;

// TEMP-BB: add an outbox-only registration to NovaCore.BuildingBlock.Infrastructure (Messaging)
/// <summary>
/// Publishes outbox rows for a service that consumes no events.
/// </summary>
public static class OutboxRelayExtensions
{
    /// <summary>
    /// Registers the relay and the publish-after-commit hook.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddOutboxRelay(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<OutboxRelayOptions>(configuration.GetSection(OutboxRelayOptions.Section));
        services.AddScoped<OutboxDispatcher>();
        services.AddScoped(BuildCommitNotification);
        services.AddSingleton<IHostedService, OutboxRelayHostedService>();

        return services;
    }

    /// <summary>
    /// Builds the hook the unit of work calls after a commit.
    /// </summary>
    /// <param name="provider">Scoped provider</param>
    /// <returns>The hook</returns>
    private static Func<IReadOnlyList<Guid>, CancellationToken, Task> BuildCommitNotification(IServiceProvider provider)
        => async (committedIds, ct) =>
        {
            var outboxStore = provider.GetRequiredService<IOutboxStore>();
            var dispatcher = provider.GetRequiredService<OutboxDispatcher>();

            foreach (var message in await outboxStore.GetByIdsAsync(committedIds, ct))
                await dispatcher.PublishAndMarkAsync(message, ct);
        };
}
