using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Tenants.Common;
using NovaCore.Tenancy.Domain.Entities.Tenants;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.CreateTenant;

public sealed class CreateTenantHandler(
    ITenantReadService tenantReadService,
    ITenantWriteService tenantWriteService,
    TenantChangePublisher changePublisher) : ICommandHandler<CreateTenantCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateTenantCommand request,
        CancellationToken ct = default)
    {
        var code = TenantCode.Create(request.Code);
        var isCodeTaken = await tenantReadService.IsCodeTakenAsync(code, ct);
        if (isCodeTaken)
            throw new ConflictException($"Tenant code '{code.Value}' already exists.");

        var tenant = Tenant.Create(
            code,
            request.Name,
            request.LogoUrl,
            request.FaviconUrl);

        await changePublisher.CommitAsync(
            async () =>
            {
                await tenantWriteService.AddAsync(tenant, ct);
                return tenant;
            },
            ct);

        return tenant.Id;
    }
}
