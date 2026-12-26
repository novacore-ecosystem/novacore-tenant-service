using NovaCore.Tenancy.Application.Abstractions.Accounts;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Domain.TenantApps;
using NovaCore.Tenancy.Domain.TenantApps.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppFirstAdmin;

public sealed class CreateTenantAppFirstAdminHandler(
    ITenantAppReadService tenantAppReadService,
    IAccountProvisioning accountProvisioning) : ICommandHandler<CreateTenantAppFirstAdminCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTenantAppFirstAdminCommand request,
        CancellationToken ct = default)
    {
        var tenantApp = await tenantAppReadService.GetDetailAsync(request.TenantAppId, ct)
            ?? throw new NotFoundException(nameof(TenantApp), request.TenantAppId);
        if (tenantApp.Status != TenantAppStatus.Active)
            throw new ConflictException("The app must be active before its first admin is created.");

        // Roles first: the account service refuses an admin without the role
        await accountProvisioning.SeedAppRolesAsync(
            tenantApp.TenantId,
            tenantApp.AppId,
            ct);

        return await accountProvisioning.CreateFirstAdminAsync(
            tenantApp.TenantId,
            tenantApp.AppId,
            request.Email.Trim(),
            request.Name.Trim(),
            ct);
    }
}
