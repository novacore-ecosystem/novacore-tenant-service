using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ChangeTenantAppPermissionScope;

public sealed class ChangeTenantAppPermissionScopeHandler(
    ITenantAppWriteService tenantAppWriteService,
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<ChangeTenantAppPermissionScopeCommand>
{
    public Task Handle(
        ChangeTenantAppPermissionScopeCommand request,
        CancellationToken ct = default)
        => changePublisher.CommitAsync(
            async () =>
            {
                var tenantApp = await tenantAppWriteService.ChangePermissionScopeAsync(
                    request.Id,
                    request.Grant,
                    request.Revoke,
                    ct);

                return await tenantWriteService.IncrementVersionAsync(tenantApp.TenantId, ct);
            },
            ct);
}
