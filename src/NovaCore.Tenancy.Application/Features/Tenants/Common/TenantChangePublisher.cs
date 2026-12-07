using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Domain.Entities.Tenants;

namespace NovaCore.Tenancy.Application.Features.Tenants.Common;

/// <summary>
/// Commits a tenant change, announces it and drops stale cached configuration.
/// </summary>
public sealed class TenantChangePublisher(
    IUnitOfWork unitOfWork,
    IOutboxStore outboxStore,
    ITenantConfigurationCache configurationCache,
    ICurrentUserService currentUser)
{
    /// <summary>
    /// Runs a change in one transaction with its integration event.
    /// </summary>
    /// <param name="change">Change that returns the affected tenant</param>
    /// <returns>The affected tenant</returns>
    public async Task<Tenant> CommitAsync(
        Func<Task<Tenant>> change,
        CancellationToken ct = default)
    {
        Tenant tenant = null!;

        await unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                tenant = await change();
                await outboxStore.EnqueueAsync(
                    new TenantVersionChangedIntegrationEvent(
                        tenant.Id,
                        tenant.Version,
                        currentUser.GetCorrelationId()),
                    ct);
            },
            ct: ct);

        await configurationCache.InvalidateAsync(
            tenant.Code.Value,
            tenant.Version,
            ct);

        return tenant;
    }
}
