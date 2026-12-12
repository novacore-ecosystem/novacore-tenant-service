using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Domain.Entities.Bootstrap;
using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.Bootstrap.Read;

public sealed class BootstrapReadService(TenancyDbContext dbContext) : IBootstrapReadService, IPersistenceService
{
    public async Task<BootstrapLayerDto[]?> FindLayersAsync(
        ClientPublicKey clientKey,
        DateTime now,
        CancellationToken ct = default)
    {
        var appClient = await dbContext.AppClients
            .AsNoTracking()
            .Include(x => x.Resources)
            .FirstOrDefaultAsync(x => x.PublicKey == clientKey, ct);

        if (appClient is not null)
            return await FindForAppClientAsync(appClient, now, ct);

        var tenantAppClient = await dbContext.TenantAppClients
            .AsNoTracking()
            .Include(x => x.Resources)
            .FirstOrDefaultAsync(x => x.PublicKey == clientKey, ct);

        return tenantAppClient is null ? null : await FindForTenantAppClientAsync(tenantAppClient, now, ct);
    }

    /// <summary>
    /// Reads the levels of a client that belongs to no tenant.
    /// </summary>
    /// <param name="client">The client</param>
    /// <param name="now">Moment to judge validity</param>
    /// <returns>The levels, or null when not usable</returns>
    private async Task<BootstrapLayerDto[]?> FindForAppClientAsync(
        AppClient client,
        DateTime now,
        CancellationToken ct)
    {
        if (!client.IsUsable(now)) return null;

        var app = await FindActiveAppAsync(client.AppId, ct);

        return app is null ? null : [ToLayer(app), ToLayer(client)];
    }

    /// <summary>
    /// Reads the levels of a client created by a tenant.
    /// </summary>
    /// <param name="client">The client</param>
    /// <param name="now">Moment to judge validity</param>
    /// <returns>The levels, or null when anything above it is not usable</returns>
    private async Task<BootstrapLayerDto[]?> FindForTenantAppClientAsync(
        TenantAppClient client,
        DateTime now,
        CancellationToken ct)
    {
        if (!client.IsUsable(now)) return null;

        var tenantApp = await dbContext.TenantApps
            .AsNoTracking()
            .Include(x => x.Resources)
            .FirstOrDefaultAsync(x => x.Id == client.TenantAppId, ct);

        if (tenantApp is null || !tenantApp.IsUsable(now)) return null;

        var tenantActive = await dbContext.Tenants
            .AnyAsync(x => x.Id == tenantApp.TenantId && x.Status == TenantStatus.Active, ct);
        var app = await FindActiveAppAsync(tenantApp.AppId, ct);

        if (!tenantActive || app is null) return null;

        return [ToLayer(app), ToLayer(tenantApp), ToLayer(client)];
    }

    /// <summary>
    /// Loads an app that tenants can use.
    /// </summary>
    /// <param name="appId">App id</param>
    /// <returns>The app, or null when missing or inactive</returns>
    private async Task<App?> FindActiveAppAsync(
        Guid appId,
        CancellationToken ct)
        => await dbContext.Apps
            .AsNoTracking()
            .Include(x => x.Resources)
            .FirstOrDefaultAsync(x => x.Id == appId && x.IsActive, ct);

    /// <summary>
    /// Maps an owner to a level.
    /// </summary>
    /// <param name="owner">Owner with content loaded</param>
    /// <typeparam name="TResource">Content type</typeparam>
    /// <returns>The level</returns>
    private static BootstrapLayerDto ToLayer<TResource>(BootstrapOwner<TResource> owner)
        where TResource : ResourceBase
        => new(
            owner.Revision,
            owner.Metadata.ToJson(),
            [.. owner.Resources.Select(x => new BootstrapResourceDto(
                x.LanguageCode?.Value,
                x.ConfigurationJson,
                x.DictionaryJson))]);
}
