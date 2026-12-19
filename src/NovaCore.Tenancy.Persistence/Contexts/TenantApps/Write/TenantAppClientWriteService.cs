using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;
using NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Write;

public sealed class TenantAppClientWriteService(
    ITenantAppClientRepository repository) : ITenantAppClientWriteService, IPersistenceService
{
    public async Task AddAsync(
        TenantAppClient client,
        CancellationToken ct = default)
    {
        await repository.AddAsync(client, ct);
    }

    public async Task RevokeAsync(
        Guid id,
        ClientRevocationReason reason,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            client => client.Revoke(reason),
            ct);
    }
}
