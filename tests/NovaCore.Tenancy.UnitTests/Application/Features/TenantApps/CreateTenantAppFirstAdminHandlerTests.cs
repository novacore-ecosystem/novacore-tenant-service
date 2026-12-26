using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Accounts;
using NovaCore.Tenancy.Application.Abstractions.Persistence.TenantApps;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.CreateTenantAppFirstAdmin;
using NovaCore.Tenancy.Application.Features.TenantApps.DTOs;
using NovaCore.Tenancy.Domain.TenantApps.Enums;

namespace NovaCore.Tenancy.UnitTests.Application.Features.TenantApps;

public sealed class CreateTenantAppFirstAdminHandlerTests
{
    private readonly ITenantAppReadService _reads = Substitute.For<ITenantAppReadService>();
    private readonly IAccountProvisioning _accounts = Substitute.For<IAccountProvisioning>();
    private readonly Guid _tenantId = Guid.CreateVersion7();
    private readonly Guid _appId = Guid.CreateVersion7();
    private readonly Guid _tenantAppId = Guid.CreateVersion7();

    private CreateTenantAppFirstAdminHandler Handler() => new(_reads, _accounts);

    private void GivenTenantApp(TenantAppStatus status)
        => _reads
            .GetDetailAsync(_tenantAppId, Arg.Any<CancellationToken>())
            .Returns(new TenantAppDetailDto(
                _tenantAppId,
                _tenantId,
                _appId,
                "account",
                status,
                null,
                1,
                "{}",
                [],
                null));

    [Fact]
    public async Task Handle_ActiveApp_SeedsTheRolesBeforeCreatingTheAdmin()
    {
        GivenTenantApp(TenantAppStatus.Active);
        var accountId = Guid.CreateVersion7();
        _accounts
            .CreateFirstAdminAsync(
                _tenantId,
                _appId,
                "admin@mail.com",
                "Admin",
                Arg.Any<CancellationToken>())
            .Returns(accountId);

        var result = await Handler().Handle(
            new CreateTenantAppFirstAdminCommand(_tenantAppId, " admin@mail.com ", " Admin "));

        result.ShouldBe(accountId);
        Received.InOrder(() =>
        {
            _accounts.SeedAppRolesAsync(_tenantId, _appId, Arg.Any<CancellationToken>());
            _accounts.CreateFirstAdminAsync(
                _tenantId,
                _appId,
                "admin@mail.com",
                "Admin",
                Arg.Any<CancellationToken>());
        });
    }

    [Fact]
    public async Task Handle_SuspendedApp_ThrowsConflictAndCallsNothing()
    {
        GivenTenantApp(TenantAppStatus.Suspended);

        await Should.ThrowAsync<ConflictException>(() => Handler().Handle(
            new CreateTenantAppFirstAdminCommand(_tenantAppId, "admin@mail.com", "Admin")));

        await _accounts.DidNotReceive().SeedAppRolesAsync(
            Arg.Any<Guid>(),
            Arg.Any<Guid>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MissingTenantApp_ThrowsNotFound()
    {
        _reads
            .GetDetailAsync(_tenantAppId, Arg.Any<CancellationToken>())
            .Returns((TenantAppDetailDto?)null);

        await Should.ThrowAsync<NotFoundException>(() => Handler().Handle(
            new CreateTenantAppFirstAdminCommand(_tenantAppId, "admin@mail.com", "Admin")));
    }
}
