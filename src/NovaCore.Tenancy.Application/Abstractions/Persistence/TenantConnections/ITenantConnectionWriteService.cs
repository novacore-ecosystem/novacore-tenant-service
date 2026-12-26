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

    /// <summary>
    /// Stages a new note for a connection
    /// </summary>
    /// <param name="tenantId">Tenant id</param>
    /// <param name="serviceId">Service id</param>
    /// <param name="name">Connection name</param>
    /// <param name="note">Note text, blank clears it</param>
    Task SetNoteAsync(
        Guid tenantId,
        Guid serviceId,
        ConnectionName name,
        string? note,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the outcome of a connection test
    /// </summary>
    /// <param name="connectionId">Connection id</param>
    /// <param name="status">Outcome</param>
    /// <param name="checkedAt">When the test ran</param>
    /// <param name="error">Short reason when it failed</param>
    Task RecordCheckAsync(
        Guid connectionId,
        ConnectionCheckStatus status,
        DateTime checkedAt,
        string? error,
        CancellationToken ct = default);
}
