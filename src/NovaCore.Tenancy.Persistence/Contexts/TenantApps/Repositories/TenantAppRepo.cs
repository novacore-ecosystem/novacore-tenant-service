namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

public sealed class TenantAppRepo(TenancyDbContext context)
    : TenancyBaseRepository<TenantApp>(context), ITenantAppRepository
{
}
