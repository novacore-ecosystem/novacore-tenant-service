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
}
