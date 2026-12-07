using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.Operators.Repositories;

public sealed class OperatorRepo(TenancyDbContext context)
    : TenancyBaseRepository<Operator>(context), IOperatorRepository
{
}
