using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Tenancy.Persistence.Contexts.Tenants.Repositories;

public interface ITenantRepository : IRepository<Tenant, Guid>
{
}
