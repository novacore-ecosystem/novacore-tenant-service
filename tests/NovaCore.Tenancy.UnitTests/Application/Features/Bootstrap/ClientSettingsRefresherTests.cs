using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Bootstrap;

public sealed class ClientSettingsRefresherTests
{
    private static readonly string _key = ClientPublicKey.Generate().Value;
    private static readonly Guid _appId = Guid.NewGuid();
    private static readonly Guid _clientId = Guid.NewGuid();
    private static readonly ClientSettingsScope _scope = new(
        ClientSettingsScopeKind.App,
        Guid.NewGuid());

    private readonly IBootstrapReadService _reads = Substitute.For<IBootstrapReadService>();
    private readonly IClientSettingsCache _cache = Substitute.For<IClientSettingsCache>();
    private readonly ClientSettingsRefresher _refresher;

    public ClientSettingsRefresherTests()
    {
        _reads
            .ListClientKeysAsync(_scope, Arg.Any<CancellationToken>())
            .Returns([_key]);
        _refresher = new ClientSettingsRefresher(
            _reads,
            new AppBootstrapBuilder(),
            _cache,
            TimeProvider.System);
    }

    [Fact]
    public async Task Refresh_UsableClient_CachesMergedSettings()
    {
        BootstrapLayerDto[] layers =
        [
            new(
                1,
                """{"registration":{"RequireApproval":true}}""",
                [],
                _appId),
            new(
                2,
                """{"branding":{"BusinessName":"Acme"}}""",
                [],
                _clientId),
        ];
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns(layers);

        await _refresher.RefreshAsync(_scope);

        var calls = _cache
            .ReceivedCalls()
            .Where(x => x.GetMethodInfo().Name == nameof(IClientSettingsCache.SetAsync))
            .ToList();

        var call = calls.ShouldHaveSingleItem();
        call.GetArguments()[0].ShouldBe(_key);
        var document = (ClientSettingsDocument)call.GetArguments()[1]!;
        document.Version.ShouldBe("1.2");
        document.AppId.ShouldBe(_appId);
        document.ClientId.ShouldBe(_clientId);
        document.Registration.ShouldNotBeNull().RequireApproval.ShouldBe(true);
        document.Branding.ShouldNotBeNull().BusinessName.ShouldBe("Acme");
    }

    [Fact]
    public async Task Refresh_ClientOfATenant_CachesTenantId()
    {
        var tenantId = Guid.CreateVersion7();
        BootstrapLayerDto[] layers =
        [
            new(1, "{}", [], _appId),
            new(
                1,
                "{}",
                [],
                Guid.CreateVersion7(),
                tenantId),
            new(1, "{}", [], _clientId),
        ];
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns(layers);

        await _refresher.RefreshAsync(_scope);

        await _cache.Received(1).SetAsync(
            _key,
            Arg.Is<ClientSettingsDocument>(x => x!.TenantId == tenantId && x.AppId == _appId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Refresh_UnusableClient_DropsEntry()
    {
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns((BootstrapLayerDto[]?)null);

        await _refresher.RefreshAsync(_scope);

        await _cache
            .Received(1)
            .RemoveAsync(_key, Arg.Any<CancellationToken>());
        await _cache.DidNotReceive().SetAsync(
            Arg.Any<string>(),
            Arg.Any<ClientSettingsDocument>(),
            Arg.Any<CancellationToken>());
    }
}
