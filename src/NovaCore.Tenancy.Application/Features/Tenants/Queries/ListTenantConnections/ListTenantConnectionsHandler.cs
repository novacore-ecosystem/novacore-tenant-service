using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.BuildingBlock.SharedKernel.Text;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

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

        return [.. rows.Select(x => ToDto(x))];
    }

    private TenantConnectionDto ToDto(TenantConnectionRow x)
    {
        var plain = secretProtector.Unprotect(x.CipherValue);

        return new TenantConnectionDto(
            x.ServiceCode,
            x.Name,
            x.Provider,
            SecretMask.Mask(plain),
            ConnectionParts.Read(plain),
            x.Note,
            x.LastCheckStatus,
            x.LastCheckedAt,
            x.LastCheckError);
    }
}
