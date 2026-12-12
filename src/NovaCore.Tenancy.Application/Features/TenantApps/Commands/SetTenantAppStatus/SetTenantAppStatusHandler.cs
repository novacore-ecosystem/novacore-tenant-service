using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Domain.Entities.TenantApps;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;

public sealed class SetTenantAppStatusHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<SetTenantAppStatusCommand>
{
    public async Task Handle(
        SetTenantAppStatusCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await tenantAppWriteService.UpdateAsync(
                request.Id,
                tenantApp => Apply(tenantApp, request),
                ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct: ct);
    }

    /// <summary>
    /// Moves the grant to the requested state and end of access.
    /// </summary>
    /// <param name="tenantApp">Grant</param>
    /// <param name="request">Input of request</param>
    private static void Apply(
        TenantApp tenantApp,
        SetTenantAppStatusCommand request)
    {
        tenantApp.Renew(request.ExpiresAt);

        switch (request.Status)
        {
            case TenantAppStatus.Active:
                tenantApp.Activate();
                break;
            case TenantAppStatus.Suspended:
                tenantApp.Suspend();
                break;
            case TenantAppStatus.Revoked:
                tenantApp.Revoke();
                break;
        }
    }
}
