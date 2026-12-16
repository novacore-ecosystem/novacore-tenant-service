using NovaCore.Tenancy.Application.Abstractions.Persistence.Services;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Tenancy.Application.Features.Tenants.Common;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;

public sealed class SetTenantConnectionHandler(
    IServiceReadService serviceReadService,
    ITenantWriteService tenantWriteService,
    ITenantConnectionWriteService connectionWriteService,
    ISecretProtector secretProtector,
    TenantChangePublisher changePublisher) : ICommandHandler<SetTenantConnectionCommand>
{
    public async Task Handle(
        SetTenantConnectionCommand request,
        CancellationToken ct = default)
    {
        var serviceCode = ServiceCode.Create(request.ServiceCode);
        var serviceId = await serviceReadService.FindActiveIdAsync(
            serviceCode,
            ct)
            ?? throw new NotFoundException("Service", serviceCode.Value);

        var value = EncryptedValue.Create(
            secretProtector.Protect(request.ConnectionString));

        await changePublisher.CommitAsync(
            async () =>
            {
                var tenant = await tenantWriteService.IncrementVersionAsync(
                    request.TenantId,
                    ct);
                await connectionWriteService.SetAsync(
                    tenant.Id,
                    serviceId,
                    ConnectionName.Create(request.Name),
                    request.Provider,
                    value,
                    ct);

                return tenant;
            },
            ct);
    }
}
