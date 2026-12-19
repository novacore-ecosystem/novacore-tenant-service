using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.ResetTenantAppLanguage;

public sealed class ResetTenantAppLanguageHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<ResetTenantAppLanguageCommand>
{
    public async Task Handle(
        ResetTenantAppLanguageCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.ResetLanguageAsync(request.Id, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
