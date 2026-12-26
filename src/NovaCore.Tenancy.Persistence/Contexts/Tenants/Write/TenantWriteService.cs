using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Persistence.Contexts.Tenants.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.Tenants.Write;

public sealed class TenantWriteService(
    ITenantRepository repository) : ITenantWriteService, IPersistenceService
{
    public Task AddAsync(
        Tenant tenant,
        CancellationToken ct = default) => repository.AddAsync(tenant, ct);

    public Task<Tenant> UpdateProfileAsync(
        Guid id,
        string name,
        string? logoUrl,
        string? faviconUrl,
        CancellationToken ct = default)
        => ChangeAsync(
            id,
            tenant => tenant.UpdateProfile(
                name,
                logoUrl,
                faviconUrl),
            ct);

    public Task<Tenant> SetStatusAsync(
        Guid id,
        TenantStatus status,
        CancellationToken ct = default)
        => ChangeAsync(
            id,
            tenant =>
            {
                switch (status)
                {
                    case TenantStatus.Active:
                        tenant.Activate();
                        break;
                    case TenantStatus.Suspended:
                        tenant.Suspend();
                        break;
                    default:
                        tenant.Disable();
                        break;
                }
            },
            ct);

    public Task<Tenant> ChangePermissionScopeAsync(
        Guid id,
        IEnumerable<string> grant,
        IEnumerable<string> revoke,
        CancellationToken ct = default)
        => ChangeAsync(
            id,
            tenant => tenant.ChangePermissionScope(grant, revoke),
            ct);

    public Task<Tenant> SetPermissionBoundaryAsync(
        Guid id,
        bool enabled,
        CancellationToken ct = default)
        => ChangeAsync(
            id,
            tenant => tenant.SetPermissionBoundary(enabled),
            ct);

    public Task<Tenant> IncrementVersionAsync(
        Guid id,
        CancellationToken ct = default)
        => ChangeAsync(
            id,
            tenant => tenant.IncrementVersion(),
            ct);

    /// <summary>
    /// Loads a tenant and applies a change to it
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <param name="change">Domain change</param>
    /// <returns>The changed tenant</returns>
    private async Task<Tenant> ChangeAsync(
        Guid id,
        Action<Tenant> change,
        CancellationToken ct = default)
    {
        Tenant changed = null!;

        await repository.UpdateAsync(
            id,
            tenant =>
            {
                change(tenant);
                changed = tenant;
            },
            ct);

        return changed;
    }
}
