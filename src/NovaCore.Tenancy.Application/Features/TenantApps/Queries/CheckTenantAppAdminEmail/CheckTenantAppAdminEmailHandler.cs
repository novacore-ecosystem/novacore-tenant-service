using NovaCore.Tenancy.Application.Abstractions.Accounts;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Queries.CheckTenantAppAdminEmail;

public sealed class CheckTenantAppAdminEmailHandler(
    ITenantAppReadService tenantAppReadService,
    IAccountProvisioning accountProvisioning) : IQueryHandler<CheckTenantAppAdminEmailQuery, string>
{
    public async Task<string> Handle(
        CheckTenantAppAdminEmailQuery request,
        CancellationToken ct = default)
    {
        var tenantApp = await tenantAppReadService.GetDetailAsync(request.TenantAppId, ct)
            ?? throw new NotFoundException(nameof(TenantApp), request.TenantAppId);

        return await accountProvisioning.CheckAdminEmailAsync(
            tenantApp.TenantId,
            tenantApp.AppId,
            request.Email.Trim(),
            ct);
    }
}
