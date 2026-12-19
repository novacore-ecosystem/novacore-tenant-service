using NovaCore.Tenancy.Application.Abstractions.Persistence.Operators;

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
