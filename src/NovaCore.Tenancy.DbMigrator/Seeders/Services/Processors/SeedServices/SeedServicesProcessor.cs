using Microsoft.EntityFrameworkCore;

using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors.SeedServices.Models;
using NovaCore.Tenancy.Domain.Services;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Apps.ValueObjects;
using NovaCore.Tenancy.Domain.Clients.ValueObjects;
using NovaCore.Tenancy.Domain.Services.ValueObjects;
using NovaCore.Tenancy.Domain.TenantSettings.ValueObjects;
using NovaCore.Tenancy.Domain.Tenants.ValueObjects;

namespace NovaCore.Tenancy.DbMigrator.Seeders.Services.Processors.SeedServices;

/// <summary>
/// Registers configured services and their default connections
/// </summary>
/// <remarks>
/// Only adds what is missing, so values changed later are kept.
/// </remarks>
public sealed class SeedServicesProcessor(
    TenancyDbContext dbContext,
    ISecretProtector secretProtector) : ProcessorBase<ProcessorOptions>
{
    public override string Name => ServiceSeederKeys.SeedServices;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var files = SeedFiles.Resolve(
            Path.Combine(
                SeedFiles.DirectoryOf(typeof(SeedServicesProcessor)),
                "Seeds"));
        foreach (var file in files)
        {
            var seeds = await SeedFiles.ReadAsync<List<ServiceSeed>>(file, ct);
            foreach (var seed in seeds)
            {
                var service = await FindOrAddAsync(seed, ct);
                AddMissingTemplates(service, seed);
            }
        }

        await dbContext.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Gets the service of a seed, registering it when new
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
    /// Encrypts and adds templates the service does not have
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
                EncryptedValue.Create(
                    secretProtector.Protect(connection.Template)));
        }
    }
}
