using NovaCore.Tenancy.Application.Features.Configurations.DTOs;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Configurations;

public interface ITenantConfigurationReadService
{
    /// <summary>
    /// Finds the code of a tenant.
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>The code, or null</returns>
    Task<string?> FindTenantCodeAsync(
        Guid tenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Loads the stored configuration of one tenant for a service.
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="tenantCode">Tenant code</param>
    /// <returns>The source data, or null</returns>
    Task<TenantConfigurationSourceDto?> FindAsync(
        ServiceCode serviceCode,
        TenantCode tenantCode,
        CancellationToken ct = default);

    /// <summary>
    /// Loads the stored configuration of every tenant for a service.
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <returns>A collection of source data</returns>
    Task<IReadOnlyList<TenantConfigurationSourceDto>> ListAsync(
        ServiceCode serviceCode,
        CancellationToken ct = default);
}
