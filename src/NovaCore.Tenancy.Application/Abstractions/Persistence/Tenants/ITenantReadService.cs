using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;

public interface ITenantReadService
{
    /// <summary>
    /// Gets a tenant with its details
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <returns>The tenant, or null</returns>
    Task<TenantDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Gets the permission scope of a tenant
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <returns>The scope, or null</returns>
    Task<TenantPermissionScopeDto?> GetPermissionScopeAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Pages through tenants
    /// </summary>
    /// <param name="search">Part of the name, or an exact code</param>
    /// <param name="pageNumber">Page number</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>A page of tenants</returns>
    Task<PaginatedResult<TenantListItemDto>> SearchAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Counts tenants and the apps they use
    /// </summary>
    /// <returns>The overview</returns>
    Task<TenantsOverviewDto> GetOverviewAsync(CancellationToken ct = default);

    /// <summary>
    /// Whether a code is taken, deleted tenants included
    /// </summary>
    /// <param name="code">Tenant code</param>
    /// <returns>True when taken</returns>
    Task<bool> IsCodeTakenAsync(
        TenantCode code,
        CancellationToken ct = default);
}
