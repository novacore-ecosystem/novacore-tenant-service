using NovaCore.BuildingBlock.Caching;
using NovaCore.BuildingBlock.Caching.Keys;
using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

namespace NovaCore.Tenancy.Infrastructure.Caching;

/// <summary>
/// Shared cache of the settings every client reads; this service is its only writer
/// </summary>
/// <remarks>
/// Entries have no expiry: they are rewritten on every change and at startup, and a missing entry means the client is not usable.
/// </remarks>
public sealed class ClientSettingsCache(
    ICacheService cacheService) : IClientSettingsCache
{
    private const string _keyFormat = "client-settings:{0}";

    public async Task SetAsync(
        string clientKey,
        ClientSettingsDocument document,
        CancellationToken ct = default)
    {
        await cacheService.SetAsync(
            CacheKey.Build(_keyFormat, clientKey),
            document,
            null,
            ct);
    }

    public async Task RemoveAsync(
        string clientKey,
        CancellationToken ct = default)
    {
        await cacheService.RemoveAsync(
            CacheKey.Build(_keyFormat, clientKey),
            ct);
    }
}
