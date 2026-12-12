using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Write;

public sealed class TenantAppWriteService(ITenantAppRepository repository) : ITenantAppWriteService, IPersistenceService
{
    public Task AddAsync(
        TenantApp entity,
        CancellationToken ct = default) => repository.AddAsync(entity, ct);

    public Task UpdateAsync(
        Guid id,
        Action<TenantApp> change,
        CancellationToken ct = default)
        => repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            change,
            ct);
}
