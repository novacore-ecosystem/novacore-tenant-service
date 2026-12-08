using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Tenancy.Domain.Entities.Operators;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Seeders;

/// <summary>
/// Creates the first operator; an existing one is left untouched.
/// </summary>
public sealed class RootOperatorSeeder(
    TenancyDbContext dbContext,
    IPasswordService passwordService,
    IConfiguration configuration,
    ILogger<RootOperatorSeeder> logger) : SeederBase<SeederOptions>
{
    /// <summary>Configuration name of the seeder.</summary>
    public override string Name => "RootOperator";

    /// <summary>
    /// Adds the root operator when missing.
    /// </summary>
    /// <param name="execution">Seeding run</param>
    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        var settings = configuration.GetSection(RootOperatorSettings.Section).Get<RootOperatorSettings>();
        if (settings is null || string.IsNullOrWhiteSpace(settings.Password))
            throw new InvalidOperationException("Root:Username, Root:Email and Root:Password are required.");

        var username = Operator.NormalizeUsername(settings.Username);
        if (await dbContext.Operators.AnyAsync(x => x.Username == username, ct))
        {
            logger.LogInformation("Root operator already exists");
            return;
        }

        dbContext.Operators.Add(Operator.Create(
            settings.Id == Guid.Empty ? Guid.CreateVersion7() : settings.Id,
            username,
            Email.Create(settings.Email),
            passwordService.Hash(settings.Password),
            isRoot: true));
        await dbContext.SaveChangesAsync(ct);
    }
}
