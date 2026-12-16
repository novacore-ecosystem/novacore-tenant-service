using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Services;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.Services.Read;

public sealed class ServiceReadService(
    TenancyDbContext dbContext) : IServiceReadService, IPersistenceService
{
    public Task<Guid?> FindActiveIdAsync(
        ServiceCode code,
        CancellationToken ct = default)
        => dbContext.Services
            .AsNoTracking()
            .Where(x => x.Code == code && x.IsActive)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(ct);
}
