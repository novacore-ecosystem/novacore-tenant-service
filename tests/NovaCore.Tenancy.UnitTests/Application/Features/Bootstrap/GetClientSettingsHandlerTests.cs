using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Caching;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetClientSettings;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Bootstrap;

public sealed class GetClientSettingsHandlerTests
{
    private static readonly string _key = ClientPublicKey.Generate().Value;

    private readonly IBootstrapReadService _reads = Substitute.For<IBootstrapReadService>();
    private readonly IClientSettingsCache _cache = Substitute.For<IClientSettingsCache>();
    private readonly GetClientSettingsHandler _handler;

    public GetClientSettingsHandlerTests()
    {
        _handler = new GetClientSettingsHandler(
            new ClientSettingsRefresher(
                _reads,
                new AppBootstrapBuilder(),
                _cache,
                TimeProvider.System));
    }

    [Fact]
    public async Task UsableClient_ReturnsAndRewritesTheCache()
    {
        var appId = Guid.NewGuid();
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns([new BootstrapLayerDto(1, "{}", [], appId)]);

        var document = await _handler.Handle(new GetClientSettingsQuery(_key));

        document.AppId.ShouldBe(appId);
        await _cache.Received(1).SetAsync(
            _key,
            document,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UnusableClient_IsNotFound()
    {
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns((BootstrapLayerDto[]?)null);

        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new GetClientSettingsQuery(_key)));
    }

    [Fact]
    public async Task MalformedKey_IsNotFoundWithoutReadingTheDatabase()
    {
        await Should.ThrowAsync<NotFoundException>(
            () => _handler.Handle(new GetClientSettingsQuery("nope")));

        await _reads.DidNotReceiveWithAnyArgs().FindLayersAsync(
            default!,
            default,
            default);
    }
}
