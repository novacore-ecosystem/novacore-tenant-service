using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

public interface ITenantAppReadService
{
    /// <summary>
    /// Lists the apps granted to a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>A collection of grants ordered by app code</returns>
    Task<TenantAppListItemDto[]> ListAsync(
        Guid tenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Gets a grant with its settings and the languages it has content for
    /// </summary>
    /// <param name="id">Tenant app id</param>
    /// <returns>The grant, or null</returns>
    Task<TenantAppDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Reads the content stored at this level for a language
    /// </summary>
    /// <param name="id">Tenant app id</param>
    /// <param name="language">Language, or null for the fallback</param>
    /// <returns>The content; empty objects when nothing is stored</returns>
    Task<ResourceDto> GetResourceAsync(
        Guid id,
        LanguageCode? language,
        CancellationToken ct = default);

    /// <summary>
    /// Whether the tenant already holds the app
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="appId">App id</param>
    /// <returns>True when granted</returns>
    Task<bool> IsGrantedAsync(
        Guid tenantId,
        Guid appId,
        CancellationToken ct = default);
}
