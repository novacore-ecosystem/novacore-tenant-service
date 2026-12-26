using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.ChangeTenantAppPermissionScope;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppPermissionBoundary;
using NovaCore.Tenancy.Application.Features.Tenants.Common;
using NovaCore.Tenancy.Domain.TenantApps;
using NovaCore.Tenancy.Domain.Tenants;

namespace NovaCore.Tenancy.UnitTests.Application.Features.TenantApps;

public sealed class TenantAppPermissionScopeHandlersTests
{
    private readonly ITenantAppWriteService _appWrites = Substitute.For<ITenantAppWriteService>();
    private readonly ITenantWriteService _tenantWrites = Substitute.For<ITenantWriteService>();
    private readonly ITenantConfigurationCache _cache = Substitute.For<ITenantConfigurationCache>();
    private readonly IEventOutbox _outbox = Substitute.For<IEventOutbox>();
    private readonly TenantChangePublisher _publisher;
    private readonly TenantApp _grant = TenantApp.Grant(Guid.CreateVersion7(), Guid.CreateVersion7());
    private readonly Tenant _tenant = Tenant.Create(TenantCode.Create("acme"), "Acme");

    public TenantAppPermissionScopeHandlersTests()
    {
        var unitOfWork = Substitute.For<IUnitOfWork>();
        unitOfWork
            .ExecuteTransactionAsync(
                Arg.Any<Func<Task>>(),
                Arg.Any<Func<Task>?>(),
                Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
        _publisher = new TenantChangePublisher(
            unitOfWork,
            _outbox,
            _cache,
            Substitute.For<ICurrentUserService>());
        _tenantWrites
            .IncrementVersionAsync(_grant.TenantId, Arg.Any<CancellationToken>())
            .Returns(_tenant);
    }

    [Fact]
    public async Task ChangeScope_ChangesTheGrantAndRaisesTheTenantVersion()
    {
        _appWrites
            .ChangePermissionScopeAsync(
                _grant.Id,
                Arg.Any<IEnumerable<string>>(),
                Arg.Any<IEnumerable<string>>(),
                Arg.Any<CancellationToken>())
            .Returns(_grant);
        var handler = new ChangeTenantAppPermissionScopeHandler(_appWrites, _tenantWrites, _publisher);

        await handler.Handle(new ChangeTenantAppPermissionScopeCommand(_grant.Id, ["a:b:view"], []));

        await _tenantWrites.Received(1).IncrementVersionAsync(_grant.TenantId, Arg.Any<CancellationToken>());
        await _cache.Received(1).InvalidateAsync("acme", _tenant.Version, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetBoundary_ChangesTheGrantAndRaisesTheTenantVersion()
    {
        _appWrites
            .SetPermissionBoundaryAsync(_grant.Id, true, Arg.Any<CancellationToken>())
            .Returns(_grant);
        var handler = new SetTenantAppPermissionBoundaryHandler(_appWrites, _tenantWrites, _publisher);

        await handler.Handle(new SetTenantAppPermissionBoundaryCommand(_grant.Id, true));

        await _tenantWrites.Received(1).IncrementVersionAsync(_grant.TenantId, Arg.Any<CancellationToken>());
    }
}
