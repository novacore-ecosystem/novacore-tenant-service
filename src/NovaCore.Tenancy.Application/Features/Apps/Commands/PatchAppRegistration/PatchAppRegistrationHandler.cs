using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppRegistration;

public sealed class PatchAppRegistrationHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<PatchAppRegistrationCommand>
{
    public async Task Handle(
        PatchAppRegistrationCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.PatchRegistrationAsync(
                    request.Id,
                    request.Patch,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
