using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenant;

public sealed class GetTenantHandler(ITenantReadService tenantReadService)
    : IQueryHandler<GetTenantQuery, TenantDetailDto>
{
    public async Task<TenantDetailDto> Handle(
        GetTenantQuery request,
        CancellationToken ct = default)
        => await tenantReadService.GetDetailAsync(request.Id, ct)
            ?? throw new NotFoundException("Tenant", request.Id);
}
