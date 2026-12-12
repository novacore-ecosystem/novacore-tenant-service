using NovaCore.BuildingBlock.Persistence.Repository;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Repositories;

public interface IAppClientRepository : IRepository<AppClient, Guid>
{
}
