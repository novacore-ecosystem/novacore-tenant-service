using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Operators;
using NovaCore.Tenancy.Persistence.Engine;

namespace NovaCore.Tenancy.Persistence.Contexts.Operators.Read;

public sealed class OperatorReadService(
    TenancyDbContext dbContext) : IOperatorReadService, IPersistenceService
{
    public Task<Operator?> FindByUsernameAsync(
        string username,
        CancellationToken ct = default)
        => dbContext.Operators
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Username == username, ct);
}
