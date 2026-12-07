using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.Tenants.Repositories;

public sealed class TenantRepo(TenancyDbContext context)
    : TenancyBaseRepository<Tenant>(context), ITenantRepository
{
}
