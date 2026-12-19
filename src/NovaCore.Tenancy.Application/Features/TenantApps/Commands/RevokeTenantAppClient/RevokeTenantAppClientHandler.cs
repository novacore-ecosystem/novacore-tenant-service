using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Clients.Enums;
using NovaCore.Tenancy.Domain.TenantApps.Enums;
using NovaCore.Tenancy.Domain.Tenants.Enums;
using NovaCore.Tenancy.Domain.Bootstrap.Enums;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.RevokeTenantAppClient;

public sealed class RevokeTenantAppClientHandler(
    ITenantAppClientWriteService clientWriteService,
    IUnitOfWork unitOfWork) : ICommandHandler<RevokeTenantAppClientCommand>
{
    public async Task Handle(
        RevokeTenantAppClientCommand request,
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
