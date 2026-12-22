using NovaCore.Tenancy.Domain.Common;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;

public interface ITenantConnectionReadService
{
    /// <summary>
    /// Finds a connection to test
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="serviceCode">Service code</param>
    /// <param name="name">Connection name</param>
    /// <returns>The connection, or null</returns>
    Task<TenantConnectionTarget?> FindTargetAsync(
        Guid tenantId,
        ServiceCode serviceCode,
        ConnectionName name,
        CancellationToken ct = default);
}

public sealed record TenantConnectionTarget(
    Guid Id,
    DataProvider Provider,
    string CipherValue);
