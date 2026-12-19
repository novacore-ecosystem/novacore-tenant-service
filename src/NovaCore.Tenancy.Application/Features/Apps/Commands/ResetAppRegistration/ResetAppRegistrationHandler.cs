using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.ResetAppRegistration;

public sealed class ResetAppRegistrationHandler(
    IAppWriteService appWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<ResetAppRegistrationCommand>
{
    public async Task Handle(
        ResetAppRegistrationCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await appWriteService.ResetRegistrationAsync(request.Id, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
