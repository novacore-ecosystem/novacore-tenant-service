using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Domain.Settings;
using NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Write;

public sealed class TenantAppWriteService(ITenantAppRepository repository) : ITenantAppWriteService, IPersistenceService
{
    public async Task AddAsync(
        TenantApp tenantApp,
        CancellationToken ct = default)
    {
        await repository.AddAsync(tenantApp, ct);
    }

    public async Task SetStatusAsync(
        Guid id,
        TenantAppStatus status,
        DateTime? expiresAt,
        CancellationToken ct = default)
    {
        await UpdateAsync(id, tenantApp => tenantApp.ChangeStatus(status, expiresAt), ct);
    }

    public async Task SetSettingsAsync(
        Guid id,
        RegistrationSettings? registration,
        BrandingSettings? branding,
        CancellationToken ct = default)
    {
        await UpdateAsync(id, tenantApp => tenantApp.SetMetadata(tenantApp.Metadata.With(registration, branding)), ct);
    }

    public async Task SetResourceAsync(
        Guid id,
        LanguageCode? language,
        string? configurationJson,
        string? dictionaryJson,
        CancellationToken ct = default)
    {
        await UpdateAsync(id, tenantApp => tenantApp.PatchResource(language, configurationJson, dictionaryJson), ct);
    }

    public async Task RemoveResourceAsync(
        Guid id,
        LanguageCode? language,
        CancellationToken ct = default)
    {
        await UpdateAsync(id, tenantApp => tenantApp.RemoveResource(language), ct);
    }

    /// <summary>
    /// Loads a grant with its content, applies a change and stages it.
    /// </summary>
    /// <param name="id">Grant id</param>
    /// <param name="change">Change to apply</param>
    private async Task UpdateAsync(
        Guid id,
        Action<TenantApp> change,
        CancellationToken ct)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            change,
            ct);
    }
}
