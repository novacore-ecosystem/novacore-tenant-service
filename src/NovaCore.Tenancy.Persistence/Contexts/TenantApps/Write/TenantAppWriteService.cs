using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;
using NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Write;

public sealed class TenantAppWriteService(
    ITenantAppRepository repository) : ITenantAppWriteService, IPersistenceService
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
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            tenantApp => tenantApp.ChangeStatus(status, expiresAt),
            ct);
    }

    public async Task SetSettingsAsync(
        Guid id,
        RegistrationSettings? registration,
        BrandingSettings? branding,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            tenantApp => tenantApp.SetMetadata(
                tenantApp.Metadata.With(registration, branding)),
            ct);
    }

    public async Task SetResourceAsync(
        Guid id,
        LanguageCode? language,
        string? configurationJson,
        string? dictionaryJson,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            tenantApp => tenantApp.PatchResource(
                language,
                configurationJson,
                dictionaryJson),
            ct);
    }

    public async Task RemoveResourceAsync(
        Guid id,
        LanguageCode? language,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            tenantApp => tenantApp.RemoveResource(language),
            ct);
    }
}
