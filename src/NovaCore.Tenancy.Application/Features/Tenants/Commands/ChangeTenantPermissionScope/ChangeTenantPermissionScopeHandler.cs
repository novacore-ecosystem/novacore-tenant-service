using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.ChangeTenantPermissionScope;

public sealed class ChangeTenantPermissionScopeHandler(
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<ChangeTenantPermissionScopeCommand>
{
    public Task Handle(
        ChangeTenantPermissionScopeCommand request,
        CancellationToken ct = default)
        => changePublisher.CommitAsync(
            () => tenantWriteService.ChangePermissionScopeAsync(
                request.Id,
                request.Grant,
                request.Revoke,
                ct),
            ct);
}
