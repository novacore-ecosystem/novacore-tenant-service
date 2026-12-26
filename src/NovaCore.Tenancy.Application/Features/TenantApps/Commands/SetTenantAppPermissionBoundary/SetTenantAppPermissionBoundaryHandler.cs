using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppPermissionBoundary;

public sealed class SetTenantAppPermissionBoundaryHandler(
    ITenantAppWriteService tenantAppWriteService,
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<SetTenantAppPermissionBoundaryCommand>
{
    public Task Handle(
        SetTenantAppPermissionBoundaryCommand request,
        CancellationToken ct = default)
        => changePublisher.CommitAsync(
            async () =>
            {
                var tenantApp = await tenantAppWriteService.SetPermissionBoundaryAsync(
                    request.Id,
                    request.Enabled,
                    ct);

                return await tenantWriteService.IncrementVersionAsync(tenantApp.TenantId, ct);
            },
            ct);
}
