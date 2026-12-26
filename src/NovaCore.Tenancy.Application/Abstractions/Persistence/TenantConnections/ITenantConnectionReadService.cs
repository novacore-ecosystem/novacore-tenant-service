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

    /// <summary>
    /// Lists the connections of a tenant
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <returns>The connections with their encrypted values</returns>
    Task<TenantConnectionRow[]> ListAsync(
        Guid tenantId,
        CancellationToken ct = default);
}

public sealed record TenantConnectionRow(
    string ServiceCode,
    string Name,
    DataProvider Provider,
    string CipherValue,
    string? Note,
    ConnectionCheckStatus? LastCheckStatus,
    DateTime? LastCheckedAt,
    string? LastCheckError);

public sealed record TenantConnectionTarget(
    Guid Id,
    DataProvider Provider,
    string CipherValue);
