using NovaCore.BuildingBlock.Application.Abstractions.Security;
using NovaCore.Tenancy.Application.Abstractions.Connectivity;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Features.Tenants.Common;
using NovaCore.Tenancy.Domain.Common;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.CheckTenantConnection;

public sealed class CheckTenantConnectionHandler(
    ITenantConnectionReadService connectionReadService,
    ITenantConnectionWriteService connectionWriteService,
    ISecretProtector secretProtector,
    IConnectionTester connectionTester,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider) : ICommandHandler<CheckTenantConnectionCommand, ConnectionCheckResultDto>
{
    public async Task<ConnectionCheckResultDto> Handle(
        CheckTenantConnectionCommand request,
        CancellationToken ct = default)
    {
        var serviceCode = ServiceCode.Create(request.ServiceCode);
        var target = await connectionReadService.FindTargetAsync(
            request.TenantId,
            serviceCode,
            ConnectionName.Create(request.Name),
            ct);

        if (request.Parts is not null)
            return await TestDraftAsync(request.Parts, target, ct);

        if (target is null)
            throw new NotFoundException("Connection", request.Name);

        // Test
        var plain = secretProtector.Unprotect(target.CipherValue);
        var outcome = await connectionTester.TestAsync(target.Provider, plain, ct);
        var status = outcome.Succeeded
            ? ConnectionCheckStatus.Succeeded
            : ConnectionCheckStatus.Failed;
        var checkedAt = timeProvider.GetUtcNow().UtcDateTime;

        // Persist the flag; the tenant version is not bumped, nothing cached changes
        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await connectionWriteService.RecordCheckAsync(
                    target.Id,
                    status,
                    checkedAt,
                    outcome.Error,
                    ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        return new ConnectionCheckResultDto(status, checkedAt, outcome.Error);
    }

    private async Task<ConnectionCheckResultDto> TestDraftAsync(
        ConnectionPartsInput parts,
        TenantConnectionTarget? target,
        CancellationToken ct)
    {
        // A missing password falls back to the stored one; nothing is saved
        var stored = target is null
            ? null
            : secretProtector.Unprotect(target.CipherValue);
        var plain = ConnectionParts.Build(parts, stored);
        var outcome = await connectionTester.TestAsync(
            DataProvider.PostgreSql,
            plain,
            ct);
        var status = outcome.Succeeded
            ? ConnectionCheckStatus.Succeeded
            : ConnectionCheckStatus.Failed;

        return new ConnectionCheckResultDto(
            status,
            timeProvider.GetUtcNow().UtcDateTime,
            outcome.Error);
    }
}
