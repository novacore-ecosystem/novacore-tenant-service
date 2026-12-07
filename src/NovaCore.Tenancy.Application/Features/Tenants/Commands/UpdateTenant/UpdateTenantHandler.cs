using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;

public sealed class UpdateTenantHandler(
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<UpdateTenantCommand>
{
    public Task Handle(
        UpdateTenantCommand request,
        CancellationToken ct = default)
        => changePublisher.CommitAsync(
            () => tenantWriteService.UpdateProfileAsync(
                request.Id,
                request.Name,
                request.LogoUrl,
                request.FaviconUrl,
                ct),
            ct);
}
