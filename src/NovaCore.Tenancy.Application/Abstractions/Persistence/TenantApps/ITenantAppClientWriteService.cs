using NovaCore.Tenancy.Domain.TenantApps;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

public interface ITenantAppClientWriteService
{
    /// <summary>
    /// Stages a new client
    /// </summary>
    /// <param name="client">Client entity</param>
    Task AddAsync(
        TenantAppClient client,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the revocation of a client
    /// </summary>
    /// <param name="id">Client id</param>
    /// <param name="reason">Why it is revoked</param>
    Task RevokeAsync(
        Guid id,
        ClientRevocationReason reason,
        CancellationToken ct = default);
}
