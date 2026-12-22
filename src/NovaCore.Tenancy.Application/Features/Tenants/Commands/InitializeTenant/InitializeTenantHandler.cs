using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantConnections;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Domain.Common;
using NovaCore.Tenancy.Domain.Tenants;

namespace NovaCore.Tenancy.Application.Features.Tenants.Commands.InitializeTenant;

public sealed class InitializeTenantHandler(
    ITenantReadService tenantReadService,
    ITenantConnectionReadService connectionReadService,
    IEventOutbox eventOutbox,
    ICurrentUserService currentUser) : ICommandHandler<InitializeTenantCommand>
{
    public async Task Handle(
        InitializeTenantCommand request,
        CancellationToken ct = default)
    {
        var tenant = await tenantReadService.GetDetailAsync(request.TenantId, ct)
            ?? throw new NotFoundException(nameof(Tenant), request.TenantId);

        // Every connection must have passed its check
        var connections = await connectionReadService.ListAsync(request.TenantId, ct);
        var hasConnections = connections.Length > 0;
        var isEveryCheckSucceeded = connections.All(x => x.LastCheckStatus == ConnectionCheckStatus.Succeeded);
        if (!hasConnections)
            throw new ConflictException("The tenant has no database connection to initialize.");
        if (!isEveryCheckSucceeded)
            throw new ConflictException("Check every connection successfully before initializing.");

        var requested = new TenantInitializeRequestedIntegrationEvent(
            tenant.Id,
            tenant.Code,
            currentUser.GetCorrelationId());
        await eventOutbox.PublishAsync(requested, ct);
    }
}
