using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppLanguage;

public sealed class PatchAppLanguageHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<PatchAppLanguageCommand>
{
    public async Task Handle(
        PatchAppLanguageCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.PatchLanguageAsync(
                    request.Id,
                    request.Patch,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
