using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppRegistration;

public sealed class PatchTenantAppRegistrationHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<PatchTenantAppRegistrationCommand>
{
    public async Task Handle(
        PatchTenantAppRegistrationCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.PatchRegistrationAsync(
                    request.Id,
                    request.Patch,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
