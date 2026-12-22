using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.Contract.Tenants.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.GrantTenantApp;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.PatchTenantAppRegistration;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;
using NovaCore.Tenancy.Domain.TenantApps;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Apps;

public sealed class TenantAppHandlersTests
{
    private readonly ITenantReadService _tenants = Substitute.For<ITenantReadService>();
    private readonly IAppReadService _apps = Substitute.For<IAppReadService>();
    private readonly ITenantAppReadService _reads = Substitute.For<ITenantAppReadService>();
    private readonly ITenantAppWriteService _writes = Substitute.For<ITenantAppWriteService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IEventOutbox _outbox = Substitute.For<IEventOutbox>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();

    public TenantAppHandlersTests()
    {
        _unitOfWork
            .ExecuteTransactionAsync(
                Arg.Any<Func<Task>>(),
                Arg.Any<Func<Task>?>(),
                Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
    }

    private GrantTenantAppHandler GrantHandler() => new(
        _tenants,
        _apps,
        _reads,
        _writes,
        _unitOfWork,
        _outbox,
        _currentUser);

    private static AppDetailDto AppDetail(Guid id, bool isActive = true)
        => new(
            id,
            "console",
            "Console",
            null,
            isActive,
            false,
            DateTime.UtcNow,
            0,
            "{}",
            []);

    private static TenantDetailDto TenantDetail(Guid id)
        => new(
            id,
            "acme",
            "Acme",
            null,
            null,
            TenantStatus.Active,
            1,
            DateTime.UtcNow,
            DateTime.UtcNow);

    [Fact]
    public async Task Grant_InactiveApp_ThrowsConflict()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        _tenants
            .GetDetailAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(TenantDetail(tenantId));
        _apps
            .GetDetailAsync(appId, Arg.Any<CancellationToken>())
            .Returns(AppDetail(appId, isActive: false));

        await Should.ThrowAsync<ConflictException>(() => GrantHandler()
            .Handle(new GrantTenantAppCommand(
                tenantId,
                appId,
                null)));
    }

    [Fact]
    public async Task Grant_AlreadyGranted_ThrowsConflict()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        _tenants
            .GetDetailAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(TenantDetail(tenantId));
        _apps
            .GetDetailAsync(appId, Arg.Any<CancellationToken>())
            .Returns(AppDetail(appId));
        _reads
            .IsGrantedAsync(
                tenantId,
                appId,
                Arg.Any<CancellationToken>())
            .Returns(true);

        await Should.ThrowAsync<ConflictException>(() => GrantHandler()
            .Handle(new GrantTenantAppCommand(
                tenantId,
                appId,
                null)));
    }

    [Fact]
    public async Task Grant_Valid_StagesGrant()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        _tenants
            .GetDetailAsync(tenantId, Arg.Any<CancellationToken>())
            .Returns(TenantDetail(tenantId));
        _apps
            .GetDetailAsync(appId, Arg.Any<CancellationToken>())
            .Returns(AppDetail(appId));

        await GrantHandler()
            .Handle(new GrantTenantAppCommand(
                tenantId,
                appId,
                null));

        await _writes.Received(1).AddAsync(
            Arg.Is<TenantApp>(x => x!.TenantId == tenantId && x.AppId == appId),
            Arg.Any<CancellationToken>());
        await _outbox.Received(1).PublishAsync(
            Arg.Is<TenantAppLinkedIntegrationEvent>(x => x!.TenantId == tenantId && x.AppId == appId && x.AppCode == "console"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetStatus_PassesStatusAndEndOfAccess()
    {
        var id = Guid.CreateVersion7();
        var handler = new SetTenantAppStatusHandler(_writes, _unitOfWork);

        await handler.Handle(
            new SetTenantAppStatusCommand(
                id,
                TenantAppStatus.Suspended,
                null));

        await _writes
            .Received(1)
            .SetStatusAsync(
                id,
                TenantAppStatus.Suspended,
                null,
                Arg.Any<CancellationToken>());
        await _unitOfWork
            .Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PatchRegistration_PassesThePatchAndSaves()
    {
        var id = Guid.CreateVersion7();
        var registration = new RegistrationSettings
        {
            RequireApproval = true,
        };
        var handler = new PatchTenantAppRegistrationHandler(_writes, _unitOfWork);

        await handler.Handle(
            new PatchTenantAppRegistrationCommand(
                id,
                registration));

        await _writes
            .Received(1)
            .PatchRegistrationAsync(
                id,
                registration,
                Arg.Any<CancellationToken>());
    }
}
