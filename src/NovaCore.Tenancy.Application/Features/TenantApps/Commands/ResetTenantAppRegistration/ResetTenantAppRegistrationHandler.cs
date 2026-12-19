using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppRegistration;

public sealed class ResetTenantAppRegistrationHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<ResetTenantAppRegistrationCommand>
{
    public async Task Handle(
        ResetTenantAppRegistrationCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.ResetRegistrationAsync(request.Id, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
