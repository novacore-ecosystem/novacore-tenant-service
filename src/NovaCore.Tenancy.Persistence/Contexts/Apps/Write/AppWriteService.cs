using System.Text.Json.Nodes;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;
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

    public async Task PatchRegistrationAsync(
        Guid id,
        RegistrationSettings patch,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            app => app.PatchRegistration(patch),
            ct);
    }

    public async Task ResetRegistrationAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            app => app.ResetRegistration(),
            ct);
    }

    public async Task PatchLanguageAsync(
        Guid id,
        LanguageSettings patch,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            app => app.PatchLanguage(patch),
            ct);
    }

    public async Task ResetLanguageAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            app => app.ResetLanguage(),
            ct);
    }

    public async Task MergeResourceAsync(
        Guid id,
        LanguageCode? language,
        JsonObject? configuration,
        JsonObject? dictionary,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            query => query.Include(x => x.Resources),
            app => app.MergeResource(
                language,
                configuration,
                dictionary),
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
