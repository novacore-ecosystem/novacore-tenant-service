using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppClients;

public sealed class ListTenantAppClientsHandler(
    ITenantAppReadService tenantAppReadService)
    : IQueryHandler<ListTenantAppClientsQuery, TenantAppClientListItemDto[]>
{
    public async Task<TenantAppClientListItemDto[]> Handle(
        ListTenantAppClientsQuery request,
        CancellationToken ct = default)
    {
        _ = await tenantAppReadService.GetDetailAsync(request.TenantAppId, ct)
            ?? throw new NotFoundException(nameof(TenantApp), request.TenantAppId);

        return await tenantAppReadService.ListClientsAsync(request.TenantAppId, ct);
    }
}
