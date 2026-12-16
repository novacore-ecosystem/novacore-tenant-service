using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantApps;

public sealed class ListTenantAppsHandler(
    ITenantAppReadService tenantAppReadService)
    : IQueryHandler<ListTenantAppsQuery, TenantAppListItemDto[]>
{
    public async Task<TenantAppListItemDto[]> Handle(
        ListTenantAppsQuery request,
        CancellationToken ct = default)
    {
        return await tenantAppReadService.ListAsync(request.TenantId, ct);
    }
}
