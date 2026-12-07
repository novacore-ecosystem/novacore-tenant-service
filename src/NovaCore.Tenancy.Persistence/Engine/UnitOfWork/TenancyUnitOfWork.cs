using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Persistence.Ef.UnitOfWork;

namespace NovaCore.Tenancy.Persistence.Engine.UnitOfWork;

public sealed class TenancyUnitOfWork(
    TenancyDbContext context,
    Func<IReadOnlyList<Guid>, CancellationToken, Task>? notifyOutboxCommittedAsync = null)
    : EfUnitOfWork<TenancyDbContext>(context, notifyOutboxCommittedAsync), IUnitOfWork
{
}
