using NovaCore.BuildingBlock.Application.Abstractions.Common;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;

namespace NovaCore.Tenancy.Persistence.Contexts.Tenants.Read;

public sealed class TenantReadService(
    TenancyDbContext dbContext) : ITenantReadService, IPersistenceService
{
    public async Task<TenantDetailDto?> GetDetailAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var tenant = await dbContext.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return tenant is null
            ? null
            : new TenantDetailDto(
                tenant.Id,
                tenant.Code.Value,
                tenant.Name,
                tenant.LogoUrl,
                tenant.FaviconUrl,
                tenant.Status,
                tenant.Version,
                tenant.CreatedAt,
                tenant.UpdatedAt);
    }

    public async Task<TenantPermissionScopeDto?> GetPermissionScopeAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var tenant = await dbContext.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return tenant is null
            ? null
            : new TenantPermissionScopeDto(
                tenant.PermissionKeys,
                tenant.PermissionBoundaryEnabled);
    }

    public async Task<PaginatedResult<TenantListItemDto>> SearchAsync(
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = Filter(dbContext.Tenants.AsNoTracking(), search);
        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new TenantListItemDto(
                x.Id,
                x.Code.Value,
                x.Name,
                x.Status,
                x.CreatedAt))
            .ToListAsync(ct);

        return PaginatedResult<TenantListItemDto>.Create(
            items,
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<TenantsOverviewDto> GetOverviewAsync(CancellationToken ct = default)
    {
        // Active links
        var activeLinks = dbContext.TenantApps
            .AsNoTracking()
            .Where(x => x.Status == TenantAppStatus.Active);

        var appCounts = await activeLinks
            .GroupBy(x => x.TenantId)
            .Select(g => new { TenantId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TenantId, x => x.Count, ct);

        // Tenants
        var tenantRows = await dbContext.Tenants
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.Id,
                Code = x.Code.Value,
                x.Name,
                x.Status,
            })
            .ToListAsync(ct);

        var tenants = tenantRows
            .Select(x => new TenantAppCountDto(
                x.Id,
                x.Code,
                x.Name,
                x.Status,
                appCounts.GetValueOrDefault(x.Id)))
            .ToArray();

        // Apps
        var tenantIds = tenants.Select(x => x.TenantId).ToArray();
        var tenantsPerApp = await activeLinks
            .Where(x => tenantIds.Contains(x.TenantId))
            .GroupBy(x => x.AppId)
            .Select(g => new { AppId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.AppId, x => x.Count, ct);

        var appRows = await dbContext.Apps
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.Id,
                Code = x.Code.Value,
                x.Name,
            })
            .ToListAsync(ct);

        var apps = appRows
            .Select(x => new AppUsageDto(
                x.Id,
                x.Code,
                x.Name,
                tenantsPerApp.GetValueOrDefault(x.Id)))
            .ToArray();

        return new TenantsOverviewDto(
            tenants.Length,
            tenants.Count(x => x.Status == TenantStatus.Active),
            tenants.Count(x => x.Status == TenantStatus.Suspended),
            tenants.Count(x => x.Status == TenantStatus.Disabled),
            tenants.Sum(x => x.ActiveApps),
            tenants,
            apps);
    }

    public Task<bool> IsCodeTakenAsync(
        TenantCode code,
        CancellationToken ct = default)
        => dbContext.Tenants
            .IgnoreQueryFilters()
            .AnyAsync(x => x.Code == code, ct);

    /// <summary>
    /// Applies the search text
    /// </summary>
    /// <param name="query">Tenant query</param>
    /// <param name="search">Part of the name, or an exact code</param>
    /// <returns>The filtered query</returns>
    private static IQueryable<Tenant> Filter(
        IQueryable<Tenant> query,
        string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return query;

        var term = search.Trim();
        var pattern = $"%{term.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

        if (!TenantCode.IsValid(term))
            return query.Where(x => EF.Functions.ILike(
                x.Name,
                pattern,
                "\\"));

        var code = TenantCode.Create(term);

        return query.Where(x => x.Code == code || EF.Functions.ILike(
            x.Name,
            pattern,
            "\\"));
    }
}
