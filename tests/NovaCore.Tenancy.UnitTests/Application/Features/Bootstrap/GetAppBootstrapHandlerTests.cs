using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Abstractions.Persistence.Bootstrap;
using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;
using NovaCore.Tenancy.Application.Features.Bootstrap.Queries.GetAppBootstrap;
using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Bootstrap;

public sealed class GetAppBootstrapHandlerTests
{
    private static readonly string _key = ClientPublicKey.Generate().Value;

    private readonly IBootstrapReadService _reads = Substitute.For<IBootstrapReadService>();
    private readonly GetAppBootstrapHandler _handler;

    public GetAppBootstrapHandlerTests()
    {
        _handler = new GetAppBootstrapHandler(
            _reads,
            new AppBootstrapBuilder(),
            new LanguageResolver("en"),
            TimeProvider.System);
    }

    [Fact]
    public async Task Handle_UnknownKey_ThrowsUnauthorized()
    {
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns((BootstrapLayerDto[]?)null);

        await Should.ThrowAsync<UnauthorizedException>(() => _handler.Handle(
            new GetAppBootstrapQuery(_key, null, null)));
    }

    [Fact]
    public async Task Handle_SameVersion_IsNotModified()
    {
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns([new BootstrapLayerDto(3, "{}", [])]);

        var result = await _handler.Handle(
            new GetAppBootstrapQuery(_key, null, "3-en"));

        result.NotModified.ShouldBeTrue();
        result.Bootstrap.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_NewVersion_ReturnsDocument()
    {
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns([new BootstrapLayerDto(4, "{}", [])]);

        var result = await _handler.Handle(
            new GetAppBootstrapQuery(_key, null, "3"));

        result.Bootstrap!.Version.ShouldBe("4-en");
    }

    [Fact]
    public async Task Handle_VersionDiffersPerLanguage_AndReportsTheLanguage()
    {
        _reads
            .FindLayersAsync(
                Arg.Any<ClientPublicKey>(),
                Arg.Any<DateTime>(),
                Arg.Any<CancellationToken>())
            .Returns([new BootstrapLayerDto(4, "{}", [])]);

        var vi = await _handler.Handle(new GetAppBootstrapQuery(_key, "vi", null));
        var fallback = await _handler.Handle(new GetAppBootstrapQuery(_key, "fr", null));

        vi.Bootstrap!.Language.ShouldBe("vi");
        vi.Bootstrap.Version.ShouldBe("4-vi");
        fallback.Bootstrap!.Language.ShouldBe("en");
    }
}
