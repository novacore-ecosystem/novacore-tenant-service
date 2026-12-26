using NovaCore.BuildingBlock.Application.Abstractions.Common;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Domain.Common;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantConnections.Read;

public sealed class TenantConnectionReadService(
    TenancyDbContext dbContext) : ITenantConnectionReadService, IPersistenceService
{
    public async Task<TenantConnectionTarget?> FindTargetAsync(
        Guid tenantId,
        ServiceCode serviceCode,
        ConnectionName name,
        CancellationToken ct = default)
        => await dbContext.TenantConnections
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && x.Name == name)
            .Join(
                dbContext.Services.Where(s => s.Code == serviceCode),
                c => c.ServiceId,
                s => s.Id,
                (c, _) => new TenantConnectionTarget(
                    c.Id,
                    c.Provider,
                    c.Value.Value))
            .FirstOrDefaultAsync(ct);

    public async Task<TenantConnectionRow[]> ListAsync(
        Guid tenantId,
        CancellationToken ct = default)
    {
        var rows = await dbContext.TenantConnections
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId)
            .Join(
                dbContext.Services,
                c => c.ServiceId,
                s => s.Id,
                (c, s) => new { s.Code, c })
            .ToListAsync(ct);

        return [.. rows
            .OrderBy(x => x.Code.Value)
            .ThenBy(x => x.c.Name.Value)
            .Select(x => new TenantConnectionRow(
                x.Code.Value,
                x.c.Name.Value,
                x.c.Provider,
                x.c.Value.Value,
                x.c.Note,
                x.c.LastCheckStatus,
                x.c.LastCheckedAt,
                x.c.LastCheckError))];
    }
}
