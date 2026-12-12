using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

public interface ITenantAppClientRepository : IRepository<TenantAppClient, Guid>
{
}
