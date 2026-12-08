using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.Tenancy.DbMigrator.Seeders.Tenancy.Processors;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Tenancy;

/// <summary>
/// Seeds the tenancy database.
/// </summary>
public sealed class TenancySeeder(
    TenancyDbContext dbContext,
    IPasswordService passwordService,
    ISecretProtector secretProtector,
    ILoggerFactory loggerFactory) : SeederBase<SeederOptions>
{
    public override string Name => TenancySeederKeys.Name;

    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        await RunProcessorAsync(
            new SeedRootOperatorProcessor(
                dbContext,
                passwordService,
                loggerFactory.CreateLogger<SeedRootOperatorProcessor>()),
            ct);
        await RunProcessorAsync(new SeedServicesProcessor(dbContext, secretProtector), ct);
    }
}
