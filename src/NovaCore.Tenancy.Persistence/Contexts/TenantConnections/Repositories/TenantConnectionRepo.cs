using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.TenantConnections.Repositories;

public sealed class TenantConnectionRepo(TenancyDbContext context)
    : TenancyBaseRepository<TenantConnection>(context), ITenantConnectionRepository
{
}
