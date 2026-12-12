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
        await unitOfWork.ExecuteTransactionAsync(async () =>
        {
            await appWriteService.UpdateAsync(
                request.Id,
                app =>
                {
                    app.UpdateDetails(request.Name.Trim(), request.Description?.Trim());

                    if (request.IsActive) app.Activate();
                    else app.Deactivate();
                },
                ct);
            await unitOfWork.SaveChangesAsync(ct);
        }, ct: ct);
    }
}
