namespace NovaCore.Tenancy.Persistence.Contexts.TenantApps.Repositories;

public sealed class TenantAppClientRepo(TenancyDbContext context)
    : TenancyBaseRepository<TenantAppClient>(context), ITenantAppClientRepository
{
}
