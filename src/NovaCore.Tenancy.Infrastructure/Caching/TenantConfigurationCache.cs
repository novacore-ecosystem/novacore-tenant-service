using Microsoft.Extensions.Options;

using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Contracts.Configuration;

namespace NovaCore.Tenancy.Infrastructure.Caching;

/// <summary>
/// Shared cache of configuration documents; this service is its only writer.
/// </summary>
/// <remarks>
/// A version marker rejects documents written by a read that raced with a change.
/// </remarks>
public sealed class TenantConfigurationCache(
    ICacheService cacheService,
    IOptions<TenantCacheSettings> options) : ITenantConfigurationCache
{
    private readonly TimeSpan _ttl = options.Value.Ttl;

    /// <summary>
    /// Reads a document that is still current.
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The document, or null</returns>
    public async Task<TenantConfigurationDocument?> GetAsync(
        string serviceCode,
        string tenantCode,
        CancellationToken ct = default)
    {
        var document = await cacheService.GetAsync<TenantConfigurationDocument>(
            TenantCacheKeys.Configuration(serviceCode, tenantCode),
            ct);
        if (document is null) return null;

        var version = await cacheService.GetAsync<int?>(TenantCacheKeys.Version(tenantCode), ct);

        return document.Version < version ? null : document;
    }

    /// <summary>
    /// Caches a document.
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="document">Configuration document</param>
    public Task SetAsync(
        string serviceCode,
        TenantConfigurationDocument document,
        CancellationToken ct = default)
        => cacheService.SetAsync(
            TenantCacheKeys.Configuration(serviceCode, document.TenantCode),
            document,
            _ttl,
            ct);

    /// <summary>
    /// Raises the version marker and removes cached documents.
    /// </summary>
    /// <param name="tenantCode">Tenant code</param>
    /// <param name="version">Current version</param>
    public async Task InvalidateAsync(
        string tenantCode,
        int version,
        CancellationToken ct = default)
    {
        await cacheService.SetAsync(
            TenantCacheKeys.Version(tenantCode),
            version,
            _ttl,
            ct);
        await cacheService.RemoveByPatternAsync(TenantCacheKeys.ConfigurationPattern(tenantCode), ct);
    }
}
