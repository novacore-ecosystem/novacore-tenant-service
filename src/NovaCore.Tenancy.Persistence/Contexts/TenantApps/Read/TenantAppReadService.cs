using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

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
                x.tenantApp.Revision))];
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
            [.. tenantApp.Resources.Select(x => x.LanguageCode?.Value)]);
    }

    public async Task<ResourceDto> GetResourceAsync(
        Guid id,
        LanguageCode? language,
        CancellationToken ct = default)
    {
        var resource = await dbContext.TenantAppResources
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.OwnerId == id && x.LanguageCode == language,
                ct);

        return new ResourceDto(
            language?.Value,
            resource?.ConfigurationJson ?? "{}",
            resource?.DictionaryJson ?? "{}");
    }

    public Task<bool> IsGrantedAsync(
        Guid tenantId,
        Guid appId,
        CancellationToken ct = default)
        => dbContext.TenantApps.AnyAsync(
            x => x.TenantId == tenantId && x.AppId == appId,
            ct);
}
