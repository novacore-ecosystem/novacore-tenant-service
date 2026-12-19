using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantStatus;

public sealed class SetTenantStatusHandler(
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<SetTenantStatusCommand>
{
    public Task Handle(
        SetTenantStatusCommand request,
        CancellationToken ct = default)
        => changePublisher.CommitAsync(
            () => tenantWriteService.SetStatusAsync(
                request.Id,
                request.Status,
                ct),
            ct);
}
