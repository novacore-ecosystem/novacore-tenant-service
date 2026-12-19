using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppLanguage;

public sealed class ResetAppLanguageHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<ResetAppLanguageCommand>
{
    public async Task Handle(
        ResetAppLanguageCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.ResetLanguageAsync(request.Id, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
