using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Bootstrap.Common;

/// <summary>
/// Rebuilds the cached settings of clients from the database
/// </summary>
/// <remarks>
/// A client that can no longer be used loses its cache entry, so readers reject it.
/// </remarks>
public sealed class ClientSettingsRefresher(
    IBootstrapReadService bootstrapReadService,
    AppBootstrapBuilder bootstrapBuilder,
    IClientSettingsCache cache,
    TimeProvider timeProvider)
{
    /// <summary>
    /// Refreshes the clients of a scope
    /// </summary>
    /// <param name="scope">Clients to refresh</param>
    public async Task RefreshAsync(
        ClientSettingsScope scope,
        CancellationToken ct = default)
    {
        var keys = await bootstrapReadService.ListClientKeysAsync(scope, ct);
        foreach (var key in keys)
            await RefreshClientAsync(key, ct);
    }

    /// <summary>
    /// Writes or drops the entry of one client
    /// </summary>
    /// <param name="key">Public key of the client</param>
    /// <returns>The settings written, or null when the client is not usable</returns>
    public async Task<ClientSettingsDocument?> RefreshClientAsync(
        string key,
        CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var layers = await bootstrapReadService.FindLayersAsync(
            ClientPublicKey.Create(key),
            now,
            ct);
        if (layers is null)
        {
            await cache.RemoveAsync(key, ct);
            return null;
        }

        var bootstrap = bootstrapBuilder.Build(layers, null);
        var settings = AppMetadata.FromJson<AppMetadata>(
            bootstrap.Settings.ToJsonString());
        var tenantId = layers
            .Select(x => x.TenantId)
            .FirstOrDefault(x => x is not null);
        var document = new ClientSettingsDocument(
            bootstrap.Version,
            layers[0].OwnerId,
            layers[^1].OwnerId,
            settings.Registration,
            tenantId);

        await cache.SetAsync(
            key,
            document,
            ct);

        return document;
    }
}
