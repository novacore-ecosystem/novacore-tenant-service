using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.ResetTenantStorage;

public sealed class ResetTenantStorageHandler(
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<ResetTenantStorageCommand>
{
    public async Task Handle(
        ResetTenantStorageCommand request,
        CancellationToken ct = default)
    {
        await changePublisher.CommitAsync(
            () => tenantWriteService.ResetStorageAsync(request.Id, ct),
            ct);
    }
}
