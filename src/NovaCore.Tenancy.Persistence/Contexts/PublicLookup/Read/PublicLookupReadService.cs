using NovaCore.BuildingBlock.Application.Abstractions.Common;
using NovaCore.Tenancy.Application.Abstractions.Persistence.PublicLookup;
using NovaCore.Tenancy.Application.Features.PublicLookup.DTOs;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;

namespace NovaCore.Tenancy.Persistence.Contexts.PublicLookup.Read;

public sealed class PublicLookupReadService(
    TenancyDbContext dbContext) : IPublicLookupReadService, IPersistenceService
{
    public async Task<PublicTenantDto[]> SearchTenantsAsync(
        string search,
        int take,
        CancellationToken ct = default)
    {
        var pattern = $"%{search.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var query = dbContext.Tenants
            .AsNoTracking()
            .Where(x => x.Status == TenantStatus.Active);

        query = TenantCode.IsValid(search)
            ? query.Where(x => x.Code == TenantCode.Create(search)
                || EF.Functions.ILike(x.Name, pattern, "\\"))
            : query.Where(x => EF.Functions.ILike(x.Name, pattern, "\\"));

        var rows = await query
            .OrderBy(x => x.Name)
            .Take(take)
            .Select(x => new { Code = x.Code.Value, x.Name })
            .ToListAsync(ct);

        return [.. rows.Select(x => new PublicTenantDto(x.Code, x.Name))];
    }

    public async Task<string?> FindClientKeyAsync(
        string tenantCode,
        string appCode,
        DateTime now,
        CancellationToken ct = default)
    {
        var isValid = TenantCode.IsValid(tenantCode) && AppCode.IsValid(appCode);
        if (!isValid) return null;

        var tenant = TenantCode.Create(tenantCode);
        var app = AppCode.Create(appCode);

        var keys = await dbContext.TenantApps
            .AsNoTracking()
            .Where(x => x.Status == TenantAppStatus.Active
                && (x.ExpiresAt == null || x.ExpiresAt > now))
            .Where(x => dbContext.Tenants.Any(t => t.Id == x.TenantId
                && t.Code == tenant
                && t.Status == TenantStatus.Active))
            .Where(x => dbContext.Apps.Any(a => a.Id == x.AppId
                && a.Code == app))
            .SelectMany(x => dbContext.TenantAppClients
                .Where(c => c.TenantAppId == x.Id
                    && c.Status == ClientStatus.Active
                    && (c.ExpiresAt == null || c.ExpiresAt > now))
                .Select(c => new { c.Name, c.PublicKey }))
            .ToListAsync(ct);

        return keys
            .OrderBy(x => x.Name, StringComparer.Ordinal)
            .Select(x => x.PublicKey.Value)
            .FirstOrDefault();
    }
}
