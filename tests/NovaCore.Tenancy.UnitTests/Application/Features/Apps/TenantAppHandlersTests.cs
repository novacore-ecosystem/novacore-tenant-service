using NovaCore.BuildingBlock.Application.Abstractions.Persistence;
using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Apps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Tenants;
using NovaCore.Tenancy.Application.Features.Apps.DTOs;
using NovaCore.Tenancy.Application.Features.Tenants.DTOs;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.GrantTenantApp;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppSettings;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.SetTenantAppStatus;
using NovaCore.Tenancy.Domain.Entities.TenantApps;
using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Domain.Settings;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Apps;

public sealed class TenantAppHandlersTests
{
    private readonly ITenantReadService _tenants = Substitute.For<ITenantReadService>();
    private readonly IAppReadService _apps = Substitute.For<IAppReadService>();
    private readonly ITenantAppReadService _reads = Substitute.For<ITenantAppReadService>();
    private readonly ITenantAppWriteService _writes = Substitute.For<ITenantAppWriteService>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    public TenantAppHandlersTests()
    {
        _unitOfWork
            .ExecuteTransactionAsync(Arg.Any<Func<Task>>(), Arg.Any<Func<Task>?>(), Arg.Any<CancellationToken>())
            .Returns(async call =>
            {
                await call.ArgAt<Func<Task>>(0)();
                return true;
            });
    }

    private GrantTenantAppHandler GrantHandler() => new(_tenants, _apps, _reads, _writes, _unitOfWork);

    private static AppDetailDto AppDetail(Guid id, bool isActive = true)
        => new(id, "console", "Console", null, isActive, 0, "{}", []);

    private static TenantDetailDto TenantDetail(Guid id)
        => new(id, "acme", "Acme", null, null, TenantStatus.Active, 1, DateTime.UtcNow, DateTime.UtcNow);

    [Fact]
    public async Task Grant_InactiveApp_ThrowsConflict()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        _tenants.GetDetailAsync(tenantId, Arg.Any<CancellationToken>()).Returns(TenantDetail(tenantId));
        _apps.GetDetailAsync(appId, Arg.Any<CancellationToken>()).Returns(AppDetail(appId, isActive: false));

        await Should.ThrowAsync<ConflictException>(() => GrantHandler().Handle(new GrantTenantAppCommand(tenantId, appId, null)));
    }

    [Fact]
    public async Task Grant_AlreadyGranted_ThrowsConflict()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        _tenants.GetDetailAsync(tenantId, Arg.Any<CancellationToken>()).Returns(TenantDetail(tenantId));
        _apps.GetDetailAsync(appId, Arg.Any<CancellationToken>()).Returns(AppDetail(appId));
        _reads.IsGrantedAsync(tenantId, appId, Arg.Any<CancellationToken>()).Returns(true);

        await Should.ThrowAsync<ConflictException>(() => GrantHandler().Handle(new GrantTenantAppCommand(tenantId, appId, null)));
    }

    [Fact]
    public async Task Grant_Valid_StagesGrant()
    {
        var tenantId = Guid.CreateVersion7();
        var appId = Guid.CreateVersion7();
        _tenants.GetDetailAsync(tenantId, Arg.Any<CancellationToken>()).Returns(TenantDetail(tenantId));
        _apps.GetDetailAsync(appId, Arg.Any<CancellationToken>()).Returns(AppDetail(appId));

        await GrantHandler().Handle(new GrantTenantAppCommand(tenantId, appId, null));

        await _writes.Received(1).AddAsync(
            Arg.Is<TenantApp>(x => x!.TenantId == tenantId && x.AppId == appId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SetStatus_Suspend_SuspendsGrant()
    {
        var tenantApp = TenantApp.Grant(Guid.CreateVersion7(), Guid.CreateVersion7());
        _writes
            .UpdateAsync(tenantApp.Id, Arg.Do<Action<TenantApp>>(change => change(tenantApp)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var handler = new SetTenantAppStatusHandler(_writes, _unitOfWork);

        await handler.Handle(new SetTenantAppStatusCommand(tenantApp.Id, TenantAppStatus.Suspended, null));

        tenantApp.Status.ShouldBe(TenantAppStatus.Suspended);
    }

    [Fact]
    public async Task SetSettings_RaisesRevisionAndKeepsOtherSections()
    {
        var tenantApp = TenantApp.Grant(Guid.CreateVersion7(), Guid.CreateVersion7());
        tenantApp.SetMetadata(new AppMetadata { Branding = new BrandingSettings { BusinessName = "Acme" } });
        _writes
            .UpdateAsync(tenantApp.Id, Arg.Do<Action<TenantApp>>(change => change(tenantApp)), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        var handler = new SetTenantAppSettingsHandler(_writes, _unitOfWork);

        await handler.Handle(new SetTenantAppSettingsCommand(
            tenantApp.Id,
            new RegistrationSettings { RequireApproval = true },
            null));

        tenantApp.Revision.ShouldBe(2);
        tenantApp.Metadata.Branding!.BusinessName.ShouldBe("Acme");
    }
}
