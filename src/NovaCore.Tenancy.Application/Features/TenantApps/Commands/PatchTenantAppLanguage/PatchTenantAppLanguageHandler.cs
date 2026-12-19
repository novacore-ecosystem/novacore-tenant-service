using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppLanguage;

public sealed class PatchTenantAppLanguageHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<PatchTenantAppLanguageCommand>
{
    public async Task Handle(
        PatchTenantAppLanguageCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.PatchLanguageAsync(
                    request.Id,
                    request.Patch,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
