using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;

public interface ITenantConnectionWriteService
{
    /// <summary>
    /// Stages a new or changed connection.
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="serviceId">Service id</param>
    /// <param name="name">Connection name</param>
    /// <param name="provider">Data provider</param>
    /// <param name="value">Encrypted connection string</param>
    Task SetAsync(
        Guid tenantId,
        Guid serviceId,
        ConnectionName name,
        DataProvider provider,
        EncryptedValue value,
        CancellationToken ct = default);
}
