using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Persistence.Ef.PostgreSql;

namespace NovaCore.Tenancy.Persistence.Engine.UnitOfWork;

public sealed class TenancyUnitOfWork(TenancyDbContext context)
    : PostgreSqlUnitOfWork<TenancyDbContext>(context), IUnitOfWork
{
}
