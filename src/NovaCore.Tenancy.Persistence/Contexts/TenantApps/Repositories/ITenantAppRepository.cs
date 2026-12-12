using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

public interface ITenantAppRepository : IRepository<TenantApp, Guid>
{
}
