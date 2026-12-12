using NovaCore.Tenancy.Domain.Entities.TenantApps;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

public interface ITenantAppClientWriteService
{
    /// <summary>
    /// Stages a new client.
    /// </summary>
    /// <param name="client">Client entity</param>
    Task AddAsync(
        TenantAppClient client,
        CancellationToken ct = default);

    /// <summary>
    /// Loads a client with its content, applies a change and stages it.
    /// </summary>
    /// <param name="id">Client id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateAsync(
        Guid id,
        Action<TenantAppClient> change,
        CancellationToken ct = default);
}
