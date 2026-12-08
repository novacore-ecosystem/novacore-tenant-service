using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.Tenancy.Domain.Entities.Operators;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Operators.Processors.SeedRootOperator;

/// <summary>
/// Creates the first operator; an existing one is left untouched.
/// </summary>
public sealed class SeedRootOperatorProcessor(
    TenancyDbContext dbContext,
    IPasswordService passwordService,
    ILogger<SeedRootOperatorProcessor> logger) : ProcessorBase<SeedRootOperatorOptions>
{
    public override string Name => OperatorSeederKeys.SeedRootOperator;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Options.Username)
            || string.IsNullOrWhiteSpace(Options.Email)
            || string.IsNullOrWhiteSpace(Options.Password))
            throw new InvalidOperationException("The root operator needs Username, Email and Password.");

        var username = Operator.NormalizeUsername(Options.Username);
        if (await dbContext.Operators.AnyAsync(x => x.Username == username, ct))
        {
            logger.LogInformation("Root operator already exists");
            return;
        }

        dbContext.Operators.Add(Operator.Create(
            Options.Id == Guid.Empty ? Guid.CreateVersion7() : Options.Id,
            username,
            Email.Create(Options.Email),
            passwordService.Hash(Options.Password),
            isRoot: true));
        await dbContext.SaveChangesAsync(ct);
    }
}
