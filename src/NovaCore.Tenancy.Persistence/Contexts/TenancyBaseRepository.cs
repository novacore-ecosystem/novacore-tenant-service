using NovaCore.BuildingBlock.Domain.Abstractions;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;

namespace NovaCore.Tenancy.Persistence.Contexts;

public abstract class TenancyBaseRepository<TEntity>(TenancyDbContext context)
    : EntityGenericRepository<TenancyDbContext, TEntity, Guid>(context)
    where TEntity : class, IEntity<Guid>
{
}
