using NovaCore.BuildingBlock.Contract.Tenants.Cache;

namespace NovaCore.Tenancy.Application.Abstractions.Caching;

public interface ITenantConfigurationCache
{
    /// <summary>
    /// Reads a cached document that is still current.
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The document, or null</returns>
    Task<TenantConfigurationDocument?> GetAsync(
        string serviceCode,
        string tenantCode,
        CancellationToken ct = default);

    /// <summary>
    /// Caches a document.
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="document">Configuration document</param>
    Task SetAsync(
        string serviceCode,
        TenantConfigurationDocument document,
        CancellationToken ct = default);

    /// <summary>
    /// Drops documents older than a version.
    /// </summary>
    /// <param name="tenantCode">Tenant code</param>
    /// <param name="version">Current version</param>
    Task InvalidateAsync(
        string tenantCode,
        int version,
        CancellationToken ct = default);
}
