using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Repositories;

public sealed class AppClientRepo(TenancyDbContext context)
    : TenancyBaseRepository<AppClient>(context), IAppClientRepository
{
}
