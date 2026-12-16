using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppSettings;

public sealed class SetAppSettingsHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<SetAppSettingsCommand>
{
    public async Task Handle(
        SetAppSettingsCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.SetSettingsAsync(
                    request.Id,
                    request.Registration,
                    request.Branding,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
