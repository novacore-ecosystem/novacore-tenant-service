using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Read;

public sealed class TenantAppReadService(
    TenancyDbContext dbContext) : ITenantAppReadService, IPersistenceService
{
    public async Task<TenantAppListItemDto[]> ListAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        var rows = await (
            from tenantApp in dbContext.TenantApps.AsNoTracking()
            join app in dbContext.Apps.AsNoTracking() on tenantApp.AppId equals app.Id
            where tenantApp.TenantId == tenantId
            select new { tenantApp, app })
            .ToListAsync(ct);

        return [.. rows
            .OrderBy(x => x.app.Code.Value, StringComparer.Ordinal)
            .Select(x => new TenantAppListItemDto(
                x.tenantApp.Id,
                x.app.Id,
                x.app.Code.Value,
                x.app.Name,
                x.tenantApp.Status,
                x.tenantApp.ExpiresAt,
                x.tenantApp.Revision,
                x.tenantApp.Note))];
    }

    public async Task<TenantAppClientListItemDto[]> ListClientsAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var rows = await dbContext.Set<TenantAppClient>()
            .AsNoTracking()
            .Where(x => x.TenantAppId == id)
            .ToListAsync(ct);

        return [.. rows
            .OrderBy(x => x.Name, StringComparer.Ordinal)
            .Select(x => new TenantAppClientListItemDto(
                x.Id,
                x.Name,
                x.PublicKey.Value,
                x.Status,
                x.ExpiresAt))];
    }

    public async Task<TenantAppDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var tenantApp = await dbContext.TenantApps
            .AsNoTracking()
            .Include(x => x.Resources)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (tenantApp is null) return null;

        var app = await dbContext.Apps
            .AsNoTracking()
            .FirstAsync(x => x.Id == tenantApp.AppId, ct);

        return new TenantAppDetailDto(
            tenantApp.Id,
            tenantApp.TenantId,
            tenantApp.AppId,
            app.Code.Value,
            tenantApp.Status,
            tenantApp.ExpiresAt,
            tenantApp.Revision,
            tenantApp.Metadata.ToJson(),
            [.. tenantApp.Resources.Select(x => x.LanguageCode?.Value)],
            tenantApp.Note);
    }

    public async Task<string?> GetDefaultLanguageAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var tenantApp = await dbContext.TenantApps
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (tenantApp is null) return null;

        var own = tenantApp.Metadata.Language?.DefaultLanguage;
        if (own is not null) return own;

        var app = await dbContext.Apps
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == tenantApp.AppId, ct);

        return app?.Metadata.Language?.DefaultLanguage;
    }

    public async Task<ResourceDto> GetResourceAsync(
        Guid id,
        LanguageCode language,
        CancellationToken ct = default)
    {
        var resources = await dbContext.TenantAppResources
            .AsNoTracking()
            .Where(x => x.OwnerId == id
                && (x.LanguageCode == null || x.LanguageCode == language))
            .ToListAsync(ct);

        var shared = resources.FirstOrDefault(x => x.LanguageCode is null);
        var specific = resources.FirstOrDefault(x => x.LanguageCode is not null);

        return new ResourceDto(
            language.Value,
            specific?.ConfigurationJson ?? "{}",
            specific?.DictionaryJson ?? "{}",
            shared?.ConfigurationJson ?? "{}",
            shared?.DictionaryJson ?? "{}");
    }

    public async Task<TenantAppPermissionScopeDto?> GetPermissionScopeAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var tenantApp = await dbContext.TenantApps
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return tenantApp is null
            ? null
            : new TenantAppPermissionScopeDto(
                tenantApp.PermissionKeys,
                tenantApp.PermissionBoundaryEnabled,
                tenantApp.PermissionVersion);
    }

    public Task<bool> IsGrantedAsync(
        Guid tenantId,
        Guid appId,
        CancellationToken ct = default)
        => dbContext.TenantApps.AnyAsync(
            x => x.TenantId == tenantId && x.AppId == appId,
            ct);
}
