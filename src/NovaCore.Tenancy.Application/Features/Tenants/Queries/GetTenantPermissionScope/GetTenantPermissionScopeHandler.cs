using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;

namespace NovaCore.Tenancy.Application.Features.Tenants.Queries.GetTenantPermissionScope;

public sealed class GetTenantPermissionScopeHandler(ITenantReadService tenantReadService)
    : IQueryHandler<GetTenantPermissionScopeQuery, TenantPermissionScopeDto>
{
    public async Task<TenantPermissionScopeDto> Handle(
        GetTenantPermissionScopeQuery request,
        CancellationToken ct = default)
        => await tenantReadService.GetPermissionScopeAsync(request.Id, ct)
            ?? throw new NotFoundException("Tenant", request.Id);
}
