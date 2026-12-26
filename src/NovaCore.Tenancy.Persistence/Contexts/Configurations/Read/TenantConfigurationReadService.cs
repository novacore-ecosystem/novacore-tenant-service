using NovaCore.Tenancy.Application.Abstractions.Persistence.Configurations;
using NovaCore.Tenancy.Application.Features.Configurations.DTOs;

namespace NovaCore.Tenancy.Persistence.Contexts.Configurations.Read;

public sealed class TenantConfigurationReadService(TenancyDbContext dbContext)
    : ITenantConfigurationReadService, IPersistenceService
{
    public async Task<string?> FindTenantCodeAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        var code = await dbContext.Tenants
            .AsNoTracking()
            .Where(x => x.Id == tenantId)
            .Select(x => x.Code)
            .FirstOrDefaultAsync(ct);

        return code?.Value;
    }

    public async Task<TenantConfigurationSourceDto?> FindAsync(
        ServiceCode serviceCode,
        TenantCode tenantCode,
        CancellationToken ct = default)
    {
        var tenants = await dbContext.Tenants
            .AsNoTracking()
            .Where(x => x.Code == tenantCode)
            .ToListAsync(ct);

        var sources = await LoadAsync(
            serviceCode,
            tenants,
            ct);

        return sources.Count > 0 ? sources[0] : null;
    }

    public async Task<IReadOnlyList<TenantConfigurationSourceDto>> ListAsync(
        ServiceCode serviceCode,
        CancellationToken ct = default)
    {
        var tenants = await dbContext.Tenants
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        return await LoadAsync(
            serviceCode,
            tenants,
            ct);
    }

    /// <summary>
    /// Loads connections and settings of tenants for an active service
    /// </summary>
    /// <param name="serviceCode">Service code</param>
    /// <param name="tenants">A collection of tenants</param>
    /// <returns>A collection of source data, empty when the service is unknown</returns>
    private async Task<IReadOnlyList<TenantConfigurationSourceDto>> LoadAsync(
        ServiceCode serviceCode,
        List<Tenant> tenants,
        CancellationToken ct = default)
    {
        if (tenants.Count == 0) return [];

        var service = await dbContext.Services
            .AsNoTracking()
            .Include(x => x.ConnectionTemplates)
            .FirstOrDefaultAsync(x => x.Code == serviceCode && x.IsActive, ct);
        if (service is null) return [];

        var tenantIds = tenants.Select(x => x.Id).ToArray();

        var connections = (await dbContext.TenantConnections
                .AsNoTracking()
                .Where(x => tenantIds.Contains(x.TenantId)
                    && x.ServiceId == service.Id
                    && x.LastCheckStatus == ConnectionCheckStatus.Succeeded)
                .ToListAsync(ct))
            .ToLookup(x => x.TenantId);

        var settings = (await dbContext.TenantSettings
                .AsNoTracking()
                .Where(x => tenantIds.Contains(x.TenantId) && (x.ServiceId == null || x.ServiceId == service.Id))
                .ToListAsync(ct))
            .ToLookup(x => x.TenantId);

        var grants = (await dbContext.TenantApps
                .AsNoTracking()
                .Where(x => tenantIds.Contains(x.TenantId))
                .ToListAsync(ct))
            .ToLookup(x => x.TenantId);

        StoredConnectionDto[] templates = [.. service.ConnectionTemplates
            .Select(x => new StoredConnectionDto(
                x.Name.Value,
                x.Provider,
                x.Template.Value))];

        return [.. tenants.Select(tenant => new TenantConfigurationSourceDto(
            tenant.Id,
            tenant.Code.Value,
            tenant.Name,
            tenant.Status,
            tenant.Version,
            [.. connections[tenant.Id].Select(x => new StoredConnectionDto(
                x.Name.Value,
                x.Provider,
                x.Value.Value))],
            templates,
            [.. settings[tenant.Id].Select(x => new StoredSettingDto(
                x.Key.Value,
                x.Value,
                x.IsSecret,
                x.ServiceId is not null))],
            [.. grants[tenant.Id].Select(x => new AppPermissionScopeDto(
                x.AppId,
                x.PermissionBoundaryEnabled,
                x.PermissionKeys,
                x.PermissionVersion))]))];
    }
}
