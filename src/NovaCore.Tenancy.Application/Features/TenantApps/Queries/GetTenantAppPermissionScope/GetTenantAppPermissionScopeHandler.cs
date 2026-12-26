using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.GetTenantAppPermissionScope;

public sealed class GetTenantAppPermissionScopeHandler(ITenantAppReadService tenantAppReadService)
    : IQueryHandler<GetTenantAppPermissionScopeQuery, TenantAppPermissionScopeDto>
{
    public async Task<TenantAppPermissionScopeDto> Handle(
        GetTenantAppPermissionScopeQuery request,
        CancellationToken ct = default)
        => await tenantAppReadService.GetPermissionScopeAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(TenantApp), request.Id);
}
