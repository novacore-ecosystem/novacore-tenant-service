using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Persistence.Contexts.Apps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Write;

public sealed class AppWriteService(IAppRepository repository) : IAppWriteService, IPersistenceService
{
    public Task AddAsync(
        App app,
        CancellationToken ct = default) => repository.AddAsync(app, ct);

    public Task UpdateAsync(
        Guid id,
        Action<App> change,
        CancellationToken ct = default)
        => repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            change,
            ct);
}
