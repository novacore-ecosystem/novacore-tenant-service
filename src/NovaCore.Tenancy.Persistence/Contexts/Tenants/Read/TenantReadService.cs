using NovaCore.BuildingBlock.Application.Abstractions.Common;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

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
                tenant.Metadata.ToJson(),
                tenant.CreatedAt,
                tenant.UpdatedAt);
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
