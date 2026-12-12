using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.Apps.Repositories;

public sealed class AppRepo(TenancyDbContext context)
    : TenancyBaseRepository<App>(context), IAppRepository
{
}
