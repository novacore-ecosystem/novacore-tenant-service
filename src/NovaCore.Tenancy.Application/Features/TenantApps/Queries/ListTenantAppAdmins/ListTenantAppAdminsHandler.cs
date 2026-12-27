using NovaCore.Tenancy.Application.Abstractions.Accounts;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.ListTenantAppAdmins;

public sealed class ListTenantAppAdminsHandler(
    ITenantAppReadService tenantAppReadService,
    IAccountProvisioning accountProvisioning) : IQueryHandler<ListTenantAppAdminsQuery, TenantAppAdminDto[]>
{
    public async Task<TenantAppAdminDto[]> Handle(
        ListTenantAppAdminsQuery request,
        CancellationToken ct = default)
    {
        var tenantApp = await tenantAppReadService.GetDetailAsync(request.TenantAppId, ct)
            ?? throw new NotFoundException(nameof(TenantApp), request.TenantAppId);

        return await accountProvisioning.ListAdminsAsync(
            tenantApp.TenantId,
            tenantApp.AppId,
            ct);
    }
}
