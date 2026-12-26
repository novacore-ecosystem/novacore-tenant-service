using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Tenants;

namespace NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;

public interface ITenantWriteService
{
    /// <summary>
    /// Stages a new tenant
    /// </summary>
    /// <param name="tenant">Tenant entity</param>
    Task AddAsync(
        Tenant tenant,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a profile change
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <param name="name">Display name</param>
    /// <param name="logoUrl">Logo address</param>
    /// <param name="faviconUrl">Favicon address</param>
    /// <returns>The changed tenant</returns>
    Task<Tenant> UpdateProfileAsync(
        Guid id,
        string name,
        string? logoUrl,
        string? faviconUrl,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a status change
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <param name="status">New status</param>
    /// <returns>The changed tenant</returns>
    Task<Tenant> SetStatusAsync(
        Guid id,
        TenantStatus status,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a permission scope change
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <param name="grant">Keys to add</param>
    /// <param name="revoke">Keys to remove</param>
    /// <returns>The changed tenant</returns>
    Task<Tenant> ChangePermissionScopeAsync(
        Guid id,
        IEnumerable<string> grant,
        IEnumerable<string> revoke,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a switch of the permission boundary
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <param name="enabled">Is enabled</param>
    /// <returns>The changed tenant</returns>
    Task<Tenant> SetPermissionBoundaryAsync(
        Guid id,
        bool enabled,
        CancellationToken ct = default);

    /// <summary>
    /// Stages a configuration version bump
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <returns>The changed tenant</returns>
    Task<Tenant> IncrementVersionAsync(
        Guid id,
        CancellationToken ct = default);
}
