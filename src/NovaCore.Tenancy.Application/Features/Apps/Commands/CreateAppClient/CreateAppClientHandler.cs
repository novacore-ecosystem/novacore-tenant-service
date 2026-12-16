using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Domain.Entities.Apps;

namespace NovaCore.Tenancy.Application.Features.Apps.Commands.CreateAppClient;

public sealed class CreateAppClientHandler(
    IAppReadService appReadService,
    IAppClientWriteService clientWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateAppClientCommand, AppClientCreatedDto>
{
    public async Task<AppClientCreatedDto> Handle(
        CreateAppClientCommand request,
        CancellationToken ct = default)
    {
        _ = await appReadService.GetDetailAsync(request.AppId, ct)
            ?? throw new NotFoundException(nameof(App), request.AppId);

        var client = AppClient.Create(
            request.AppId,
            request.Name.Trim(),
            request.ExpiresAt);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await clientWriteService.AddAsync(client, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        return new AppClientCreatedDto(client.Id, client.PublicKey.Value);
    }
}
