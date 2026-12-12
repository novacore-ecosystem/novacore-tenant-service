using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppSettings;

public sealed class SetTenantAppSettingsHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<SetTenantAppSettingsCommand>
{
    public async Task Handle(
        SetTenantAppSettingsCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await tenantAppWriteService.UpdateAsync(
                request.Id,
                tenantApp => tenantApp.SetMetadata(tenantApp.Metadata.With(request.Registration, request.Branding)),
                ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct: ct);
    }
}
