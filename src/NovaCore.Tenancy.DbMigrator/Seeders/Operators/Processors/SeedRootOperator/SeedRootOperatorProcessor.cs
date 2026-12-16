using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.BuildingBlock.Migration;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.Tenancy.Domain.Entities.Operators;
using NovaCore.Tenancy.Persistence.Engine;
using NovaCore.Tenancy.DbMigrator.Seeders.Operators.Processors.SeedRootOperator.Models;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Operators.Processors.SeedRootOperator;

/// <summary>
/// Creates the first operator; an existing one is left untouched
/// </summary>
public sealed class SeedRootOperatorProcessor(
    TenancyDbContext dbContext,
    IPasswordService passwordService,
    ILogger<SeedRootOperatorProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private const string _seedKey = "root-operator";

    public override string Name => OperatorSeederKeys.SeedRootOperator;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var seed = await ReadSeedAsync(ct);

        if (string.IsNullOrWhiteSpace(seed.Username)
            || string.IsNullOrWhiteSpace(seed.Email)
            || string.IsNullOrWhiteSpace(seed.Password))
            throw new InvalidOperationException("The root operator needs Username, Email and Password in root-operator.secret.seed.json.");

        var username = Operator.NormalizeUsername(seed.Username);
        if (await dbContext.Operators.AnyAsync(x => x.Username == username, ct))
        {
            logger.LogInformation("Root operator already exists");
            return;
        }

        var id = Guid.TryParse(
            seed.Id,
            out var fixedId) && fixedId != Guid.Empty
            ? fixedId
            : Guid.CreateVersion7();
        dbContext.Operators.Add(Operator.Create(
            id,
            username,
            Email.Create(seed.Email),
            passwordService.Hash(seed.Password),
            isRoot: true));
        await dbContext.SaveChangesAsync(ct);
    }

    private static async Task<RootOperatorSeed> ReadSeedAsync(
        CancellationToken ct)
    {
        var files = SeedFiles.Resolve(
            Path.Combine(
                SeedFiles.DirectoryOf(typeof(SeedRootOperatorProcessor)),
                "Seeds"));
        var file = files.FirstOrDefault(x => x.Key == _seedKey)
            ?? throw new InvalidOperationException($"Seed file {_seedKey}{SeedFiles.Suffix} is missing next to the processor.");

        return await SeedFiles.ReadAsync<RootOperatorSeed>(file, ct);
    }
}