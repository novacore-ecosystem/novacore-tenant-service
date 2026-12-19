using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenantsOverview;

public sealed class GetTenantsOverviewHandler(ITenantReadService tenantReadService)
    : IQueryHandler<GetTenantsOverviewQuery, TenantsOverviewDto>
{
    public Task<TenantsOverviewDto> Handle(
        GetTenantsOverviewQuery request,
        CancellationToken ct = default)
        => tenantReadService.GetOverviewAsync(ct);
}
