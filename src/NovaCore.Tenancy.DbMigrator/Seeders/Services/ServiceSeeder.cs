using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors.SeedServices;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Services;

/// <summary>
/// Seeds the catalog of back-end services
/// </summary>
public sealed class ServiceSeeder(
    TenancyDbContext dbContext,
    ISecretProtector secretProtector) : SeederBase<SeederOptions>
{
    public override string Name => ServiceSeederKeys.Name;

    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        // Register services and their default connections
        await RunProcessorAsync(
            new SeedServicesProcessor(dbContext, secretProtector),
            ct);
    }
}
