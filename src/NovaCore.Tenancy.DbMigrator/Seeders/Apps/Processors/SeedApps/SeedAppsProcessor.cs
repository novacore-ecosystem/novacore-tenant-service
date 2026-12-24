using Microsoft.EntityFrameworkCore;

using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.Tenancy.Domain.Apps;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Apps.ValueObjects;
using NovaCore.Tenancy.Domain.Clients.ValueObjects;
using NovaCore.Tenancy.Domain.Services.ValueObjects;
using NovaCore.Tenancy.Domain.TenantSettings.ValueObjects;
using NovaCore.Tenancy.Domain.Tenants.ValueObjects;
using NovaCore.Tenancy.DbMigrator.Seeders.Apps.Processors.SeedApps.Models;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Apps.Processors.SeedApps;

/// <summary>
/// Creates the configured apps and their clients; existing ones are left untouched
/// </summary>
public sealed class SeedAppsProcessor(
    TenancyDbContext dbContext,
    ILogger<SeedAppsProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    public override string Name => AppSeederKeys.SeedApps;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var files = SeedFiles.Resolve(
            Path.Combine(
                SeedFiles.DirectoryOf(typeof(SeedAppsProcessor)),
                "Seeds"));
        foreach (var file in files)
        {
            var seeds = await SeedFiles.ReadAsync<List<AppSeed>>(file, ct);
            foreach (var seed in seeds)
            {
                var app = await EnsureAppAsync(seed, ct);

                foreach (var clientSeed in seed.Clients)
                    await EnsureClientAsync(
                        app,
                        clientSeed,
                        ct);
            }
        }
    }

    /// <summary>
    /// Finds the app by code or creates it
    /// </summary>
    /// <param name="seed">Configured app</param>
    /// <returns>The app</returns>
    private async Task<App> EnsureAppAsync(
        AppSeed seed,
        CancellationToken ct)
    {
        var code = AppCode.Create(seed.Code);
        var existing = await dbContext.Apps.FirstOrDefaultAsync(
            x => x.Code == code,
            ct);
        if (existing is not null)
        {
            if (existing.IsSystem) return existing;

            existing.MarkSystem();
            await dbContext.SaveChangesAsync(ct);

            return existing;
        }

        var app = App.Create(
            code,
            seed.Name,
            seed.Description,
            isSystem: true);
        dbContext.Apps.Add(app);
        await dbContext.SaveChangesAsync(ct);
        logger.LogInformation("Seeded app {Code}", code.Value);

        return app;
    }

    /// <summary>
    /// Creates the client when the app has none with that name
    /// </summary>
    /// <param name="app">Owning app</param>
    /// <param name="seed">Configured client</param>
    private async Task EnsureClientAsync(
        App app,
        AppClientSeed seed,
        CancellationToken ct)
    {
        if (await dbContext.AppClients.AnyAsync(x => x.AppId == app.Id && x.Name == seed.Name, ct)) return;

        var client = AppClient.Create(
            app.Id,
            seed.Name,
            publicKey: string.IsNullOrWhiteSpace(seed.PublicKey)
                ? null
                : ClientPublicKey.Create(seed.PublicKey));
        dbContext.AppClients.Add(client);
        await dbContext.SaveChangesAsync(ct);
        logger.LogInformation(
            "Seeded client {Name} of app {Code} with key {Key}",
            seed.Name,
            app.Code.Value,
            client.PublicKey.Value);
    }
}
