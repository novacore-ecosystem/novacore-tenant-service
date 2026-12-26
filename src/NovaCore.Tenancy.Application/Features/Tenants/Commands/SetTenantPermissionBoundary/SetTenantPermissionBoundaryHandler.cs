using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantPermissionBoundary;

public sealed class SetTenantPermissionBoundaryHandler(
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<SetTenantPermissionBoundaryCommand>
{
    public Task Handle(
        SetTenantPermissionBoundaryCommand request,
        CancellationToken ct = default)
        => changePublisher.CommitAsync(
            () => tenantWriteService.SetPermissionBoundaryAsync(
                request.Id,
                request.Enabled,
                ct),
            ct);
}
