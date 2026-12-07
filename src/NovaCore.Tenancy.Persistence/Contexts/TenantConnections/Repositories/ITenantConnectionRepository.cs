using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantConnections.Repositories;

public interface ITenantConnectionRepository : IRepository<TenantConnection, Guid>
{
}
