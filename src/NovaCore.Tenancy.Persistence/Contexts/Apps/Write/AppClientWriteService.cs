using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Persistence.Contexts.Apps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Write;

public sealed class AppClientWriteService(IAppClientRepository repository) : IAppClientWriteService, IPersistenceService
{
    public Task AddAsync(
        AppClient client,
        CancellationToken ct = default) => repository.AddAsync(client, ct);

    public Task UpdateAsync(
        Guid id,
        Action<AppClient> change,
        CancellationToken ct = default)
        => repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            change,
            ct);
}
