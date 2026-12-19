using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.PatchTenantStorage;

public sealed class PatchTenantStorageHandler(
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<PatchTenantStorageCommand>
{
    public async Task Handle(
        PatchTenantStorageCommand request,
        CancellationToken ct = default)
    {
        await changePublisher.CommitAsync(
            () => tenantWriteService.PatchStorageAsync(
                request.Id,
                request.Patch,
                ct),
            ct);
    }
}
