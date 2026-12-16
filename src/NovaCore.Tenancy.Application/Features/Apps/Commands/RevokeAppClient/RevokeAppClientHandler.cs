using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Domain.Enums;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.RevokeAppClient;

public sealed class RevokeAppClientHandler(
    IAppClientWriteService clientWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<RevokeAppClientCommand>
{
    public async Task Handle(
        RevokeAppClientCommand request,
        CancellationToken ct = default)
    {
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await clientWriteService.RevokeAsync(
                    request.Id,
                    ClientRevocationReason.AdminForced,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);
    }
}
