using Microsoft.EntityFrameworkCore;

using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Tenancy.Domain.Entities.Services;
using NovaCore.Tenancy.Domain.ValueObjects;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.DbMigrator.Seeders;

/// <summary>
/// Registers configured services and their default connections.
/// </summary>
/// <remarks>
/// Only adds what is missing, so values changed later are kept.
/// </remarks>
public sealed class ServiceSeeder(
    TenancyDbContext dbContext,
    ISecretProtector secretProtector) : SeederBase<ServiceSeederOptions>
{
    /// <summary>Configuration name of the seeder.</summary>
    public override string Name => "Services";

    /// <summary>
    /// Adds missing services and templates.
    /// </summary>
    /// <param name="execution">Seeding run</param>
    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        foreach (var seed in Options.Items)
        {
            var service = await FindOrAddAsync(seed, ct);
            AddMissingTemplates(service, seed);
        }

        await dbContext.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Gets the service of a seed, registering it when new.
    /// </summary>
    /// <param name="seed">Service seed</param>
    /// <returns>The service</returns>
    private async Task<ServiceDefinition> FindOrAddAsync(
        ServiceSeed seed,
        CancellationToken ct = default)
    {
        var code = ServiceCode.Create(seed.Code);
        var service = await dbContext.Services
            .Include(x => x.ConnectionTemplates)
            .FirstOrDefaultAsync(x => x.Code == code, ct);
        if (service is not null) return service;

        service = ServiceDefinition.Create(code, seed.Name);
        dbContext.Services.Add(service);

        return service;
    }

    /// <summary>
    /// Encrypts and adds templates the service does not have.
    /// </summary>
    /// <param name="service">Service entity</param>
    /// <param name="seed">Service seed</param>
    private void AddMissingTemplates(
        ServiceDefinition service,
        ServiceSeed seed)
    {
        foreach (var connection in seed.Connections)
        {
            var name = ConnectionName.Create(connection.Name);
            if (service.ConnectionTemplates.Any(x => x.Name == name)) continue;

            service.SetConnectionTemplate(
                name,
                connection.Provider,
                EncryptedValue.Create(secretProtector.Protect(connection.Template)));
        }
    }
}
