using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.SharedKernel.Text;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.ListTenantConnections;

public sealed class ListTenantConnectionsHandler(
    ITenantReadService tenantReadService,
    ITenantConnectionReadService connectionReadService,
    ISecretProtector secretProtector) : IQueryHandler<ListTenantConnectionsQuery, TenantConnectionDto[]>
{
    public async Task<TenantConnectionDto[]> Handle(
        ListTenantConnectionsQuery request,
        CancellationToken ct = default)
    {
        _ = await tenantReadService.GetDetailAsync(request.TenantId, ct)
            ?? throw new NotFoundException("Tenant", request.TenantId);

        var rows = await connectionReadService.ListAsync(request.TenantId, ct);

        return [.. rows.Select(x => new TenantConnectionDto(
            x.ServiceCode,
            x.Name,
            x.Provider,
            SecretMask.Mask(secretProtector.Unprotect(x.CipherValue)),
            x.LastCheckStatus,
            x.LastCheckedAt,
            x.LastCheckError))];
    }
}
