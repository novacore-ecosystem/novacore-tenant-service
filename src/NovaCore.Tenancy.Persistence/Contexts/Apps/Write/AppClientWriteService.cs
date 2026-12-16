using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Persistence.Contexts.Apps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Write;

public sealed class AppClientWriteService(
    IAppClientRepository repository) : IAppClientWriteService, IPersistenceService
{
    public async Task AddAsync(
        AppClient client,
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
