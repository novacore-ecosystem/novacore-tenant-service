using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.Tenancy.DbMigrator.Seeders.Apps.Processors.SeedApps;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Apps;

/// <summary>
/// Seeds the apps of the ecosystem and their tenant-less clients
/// </summary>
public sealed class AppSeeder(
    TenancyDbContext dbContext,
    ILoggerFactory loggerFactory) : SeederBase<SeederOptions>
{
    public override string Name => AppSeederKeys.Name;

    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        await RunProcessorAsync(
            new SeedAppsProcessor(
                dbContext,
                loggerFactory.CreateLogger<SeedAppsProcessor>()),
            ct);
    }
}
