using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Domain.Entities.Tenants;

namespace NovaCore.Tenancy.Application.Features.Tenants.Common;

/// <summary>
/// Commits a tenant change, drops stale cached configuration and announces the change.
/// </summary>
/// <remarks>
/// The event goes out after the commit, so a crash in between loses the event but not the data;
/// consumers then pick the change up when their cached configuration expires.
/// </remarks>
public sealed class TenantChangePublisher(
    IUnitOfWork unitOfWork,
    IEventOutbox eventOutbox,
    ITenantConfigurationCache configurationCache,
    ICurrentUserService currentUser)
{
    /// <summary>
    /// Runs a change in one transaction, then invalidates the cache and publishes the version event.
    /// </summary>
    /// <param name="change">Change that returns the affected tenant</param>
    /// <returns>The affected tenant</returns>
    public async Task<Tenant> CommitAsync(
        Func<Task<Tenant>> change,
        CancellationToken ct = default)
    {
        Tenant tenant = null!;

        await unitOfWork.ExecuteTransactionAsync(
            async () => tenant = await change(),
            ct: ct);

        await configurationCache.InvalidateAsync(
            tenant.Code.Value,
            tenant.Version,
            ct);

        await eventOutbox.PublishAsync(
            new TenantVersionChangedIntegrationEvent(
                tenant.Id,
                tenant.Version,
                currentUser.GetCorrelationId()),
            ct);

        return tenant;
    }
}
