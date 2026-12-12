using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Write;

public sealed class TenantAppClientWriteService(ITenantAppClientRepository repository) : ITenantAppClientWriteService, IPersistenceService
{
    public Task AddAsync(
        TenantAppClient entity,
        CancellationToken ct = default) => repository.AddAsync(entity, ct);

    public Task UpdateAsync(
        Guid id,
        Action<TenantAppClient> change,
        CancellationToken ct = default)
        => repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            change,
            ct);
}
