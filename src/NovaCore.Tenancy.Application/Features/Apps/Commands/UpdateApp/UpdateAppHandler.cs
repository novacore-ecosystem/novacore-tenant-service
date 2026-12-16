using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.UpdateApp;

public sealed class UpdateAppHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateAppCommand>
{
    public async Task Handle(
        UpdateAppCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.UpdateDetailsAsync(
                    request.Id,
                    request.Name.Trim(),
                    request.Description?.Trim(),
                    request.IsActive,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
