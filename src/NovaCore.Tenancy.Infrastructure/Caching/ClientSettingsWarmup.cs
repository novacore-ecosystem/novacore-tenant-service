using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using NovaCore.Tenancy.Application.Features.Bootstrap.Common;

namespace NovaCore.Tenancy.Infrastructure.Caching;

/// <summary>
/// Fills the client settings cache when the service starts.
/// </summary>
/// <remarks>
/// A failure is logged and does not stop the service; the next change rewrites the entries it touches.
/// </remarks>
public sealed class ClientSettingsWarmup(
    IServiceScopeFactory scopeFactory,
    ILogger<ClientSettingsWarmup> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var refresher = scope.ServiceProvider.GetRequiredService<ClientSettingsRefresher>();
            await refresher.RefreshAsync(ClientSettingsScope.All, ct);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Client settings cache warm-up failed");
        }
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}
