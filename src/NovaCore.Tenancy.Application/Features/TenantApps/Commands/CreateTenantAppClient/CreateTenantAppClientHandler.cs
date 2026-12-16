using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Domain.Entities.TenantApps;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppClient;

public sealed class CreateTenantAppClientHandler(
    ITenantAppReadService tenantAppReadService,
    ITenantAppClientWriteService clientWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateTenantAppClientCommand, TenantAppClientCreatedDto>
{
    public async Task<TenantAppClientCreatedDto> Handle(
        CreateTenantAppClientCommand request,
        CancellationToken ct = default)
    {
        _ = await tenantAppReadService.GetDetailAsync(request.TenantAppId, ct)
            ?? throw new NotFoundException(nameof(TenantApp), request.TenantAppId);

        var client = TenantAppClient.Create(
            request.TenantAppId,
            request.Name.Trim(),
            request.ExpiresAt);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await clientWriteService.AddAsync(client, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        return new TenantAppClientCreatedDto(client.Id, client.PublicKey.Value);
    }
}
