using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.Tenancy.DbMigrator.Seeders.Operators.Processors.SeedRootOperator;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Operators;

/// <summary>
/// Seeds accounts that administer this service.
/// </summary>
public sealed class OperatorSeeder(
    TenancyDbContext dbContext,
    IPasswordService passwordService,
    ILoggerFactory loggerFactory) : SeederBase<SeederOptions>
{
    public override string Name => OperatorSeederKeys.Name;

    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        // Create the root operator
        await RunProcessorAsync(
            new SeedRootOperatorProcessor(
                dbContext,
                passwordService,
                loggerFactory.CreateLogger<SeedRootOperatorProcessor>()),
            ct);
    }
}
