using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;

public interface ITenantConnectionWriteService
{
    /// <summary>
    /// Stages a new or changed connection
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
