using NovaCore.Tenancy.Application.Abstractions.Persistence.Services;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantConnection;

public sealed class SetTenantConnectionHandler(
    IServiceReadService serviceReadService,
    ITenantWriteService tenantWriteService,
    ITenantConnectionReadService connectionReadService,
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

        var connectionString = await ResolveConnectionStringAsync(request, ct);
        var value = EncryptedValue.Create(
            secretProtector.Protect(connectionString));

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

    private async Task<string> ResolveConnectionStringAsync(
        SetTenantConnectionCommand request,
        CancellationToken ct)
    {
        if (request.Parts is null) return request.ConnectionString!;

        var rows = await connectionReadService.ListAsync(request.TenantId, ct);
        var current = rows.FirstOrDefault(x => x.ServiceCode == request.ServiceCode
            && x.Name == request.Name);
        var existing = current is null
            ? null
            : secretProtector.Unprotect(current.CipherValue);

        return ConnectionParts.Build(request.Parts, existing);
    }
}
