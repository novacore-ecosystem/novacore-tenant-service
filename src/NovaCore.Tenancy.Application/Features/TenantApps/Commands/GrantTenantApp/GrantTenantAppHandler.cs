using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Domain.Entities.Apps;
using NovaCore.Tenancy.Domain.Entities.TenantApps;
using NovaCore.Tenancy.Domain.Entities.Tenants;

namespace NovaCore.Tenancy.Application.Features.TenantApps.Commands.GrantTenantApp;

public sealed class GrantTenantAppHandler(
    ITenantReadService tenantReadService,
    IAppReadService appReadService,
    ITenantAppReadService tenantAppReadService,
    ITenantAppWriteService tenantAppWriteService,
    IUnitOfWork unitOfWork,
    IEventOutbox eventOutbox,
    ICurrentUserService currentUser) : ICommandHandler<GrantTenantAppCommand, Guid>
{
    public async Task<Guid> Handle(
        GrantTenantAppCommand request,
        CancellationToken ct = default)
    {
        _ = await tenantReadService.GetDetailAsync(request.TenantId, ct)
            ?? throw new NotFoundException(nameof(Tenant), request.TenantId);

        var app = await appReadService.GetDetailAsync(request.AppId, ct)
            ?? throw new NotFoundException(nameof(App), request.AppId);
        if (!app.IsActive)
            throw new ConflictException($"App '{app.Code}' is not active.");

        var isGranted = await tenantAppReadService.IsGrantedAsync(
            request.TenantId,
            request.AppId,
            ct);
        if (isGranted)
            throw new ConflictException($"The tenant already holds app '{app.Code}'.");

        var tenantApp = TenantApp.Grant(
            request.TenantId,
            request.AppId,
            request.ExpiresAt);

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                await tenantAppWriteService.AddAsync(tenantApp, ct);
                await unitOfWork.SaveChangesAsync(ct);
            },
            ct: ct);

        var appLinked = new TenantAppLinkedIntegrationEvent(
            request.TenantId,
            request.AppId,
            app.Code,
            currentUser.GetCorrelationId());
        await eventOutbox.PublishAsync(appLinked, ct);

        return tenantApp.Id;
    }
}
