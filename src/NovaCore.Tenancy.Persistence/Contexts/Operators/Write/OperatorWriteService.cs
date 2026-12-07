using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Persistence;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Operators;
using NovaCore.Tenancy.Persistence.Contexts.Operators.Repositories;

namespace NovaCore.Tenancy.Persistence.Contexts.Operators.Write;

public sealed class OperatorWriteService(
    IOperatorRepository repository,
    IUnitOfWork unitOfWork) : IOperatorWriteService, IPersistenceService
{
    public async Task RecordLoginAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await repository.UpdateAsync(
            id,
            account => account.RecordLogin(),
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
