using NovaCore.BuildingBlock.Domain.Abstractions;
using NovaCore.BuildingBlock.Persistence.Ef.Repository;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts;

public abstract class TenancyBaseRepository<TEntity>(TenancyDbContext context)
    : EntityGenericRepository<TenancyDbContext, TEntity, Guid>(context)
    where TEntity : class, IEntity<Guid>
{
}
