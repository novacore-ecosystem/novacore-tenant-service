using NovaCore.Tenancy.Domain.Tenants;
using NovaCore.Tenancy.Domain.Tenants.ValueObjects;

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
    /// Stages a change of the given storage properties
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <param name="patch">Storage settings holding only the properties to change</param>
    /// <returns>The changed tenant</returns>
    Task<Tenant> PatchStorageAsync(
        Guid id,
        StorageSettings patch,
        CancellationToken ct = default);

    /// <summary>
    /// Stages the removal of the storage group
    /// </summary>
    /// <param name="id">Tenant id</param>
    /// <returns>The changed tenant</returns>
    Task<Tenant> ResetStorageAsync(
        Guid id,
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
