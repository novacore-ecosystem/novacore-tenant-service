using NovaCore.Tenancy.Domain.Entities.TenantApps;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

public interface ITenantAppWriteService
{
    /// <summary>
    /// Stages a new grant.
    /// </summary>
    /// <param name="tenantApp">Grant entity</param>
    Task AddAsync(
        TenantApp tenantApp,
        CancellationToken ct = default);

    /// <summary>
    /// Loads a grant with its content, applies a change and stages it.
    /// </summary>
    /// <param name="id">Tenant app id</param>
    /// <param name="change">Change to apply</param>
    Task UpdateAsync(
        Guid id,
        Action<TenantApp> change,
        CancellationToken ct = default);
}
