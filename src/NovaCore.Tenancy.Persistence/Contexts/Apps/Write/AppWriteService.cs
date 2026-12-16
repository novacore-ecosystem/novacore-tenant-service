using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Domain.Settings;
using NovaCore.Tenancy.Persistence.Contexts.Apps.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Write;

public sealed class AppWriteService(
    IAppRepository repository) : IAppWriteService, IPersistenceService
{
    public async Task AddAsync(
        App app,
        CancellationToken ct = default)
    {
        await repository.AddAsync(app, ct);
    }

    public async Task UpdateDetailsAsync(
        Guid id,
        string name,
        string? description,
        bool isActive,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            app =>
            {
                app.UpdateDetails(name, description);

                if (isActive) app.Activate();
                else app.Deactivate();
            },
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
            app => app.SetMetadata(app.Metadata.With(registration, branding)),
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
            app => app.PatchResource(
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
            app => app.RemoveResource(language),
            ct);
    }
}
