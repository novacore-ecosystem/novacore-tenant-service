using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppNote;

public sealed class SetTenantAppNoteHandler(
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<SetTenantAppNoteCommand>
{
    public async Task Handle(
        SetTenantAppNoteCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.SetNoteAsync(
                    request.Id,
                    request.Note,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
