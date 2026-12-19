using NovaCore.Tenancy.Application.Features.Common;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Common;

public sealed class LanguageResolverTests
{
    private readonly LanguageResolver _resolver = new("en");

    [Theory]
    [InlineData(null, "en")]
    [InlineData("", "en")]
    [InlineData("vi", "vi")]
    [InlineData("VI", "vi")]
    [InlineData("vi-VN", "vi")]
    [InlineData("fr, vi;q=0.8", "vi")]
    [InlineData("en;q=0.2, vi;q=0.9", "vi")]
    [InlineData("fr, de;q=0.5", "en")]
    [InlineData("*", "en")]
    [InlineData("vi;q=abc", "en")]
    public void Resolve_PicksTheBestSupportedTagOrTheDefault(string? header, string expected)
    {
        _resolver.Resolve(header).Value.ShouldBe(expected);
    }

    [Fact]
    public void Resolve_UsesTheConfiguredDefault()
    {
        new LanguageResolver("vi").Resolve("fr").Value.ShouldBe("vi");
    }

    [Fact]
    public void Constructor_RejectsAnUnsupportedDefault()
    {
        Should.Throw<Exception>(() => new LanguageResolver("xx"));
    }

    [Theory]
    [InlineData(null, "vi", "vi")]
    [InlineData("fr", "vi", "vi")]
    [InlineData("en", "vi", "en")]
    [InlineData("fr", "xx", "en")]
    public void Resolve_UsesTheOwnerDefaultBeforeTheServiceOne(string? header, string ownerDefault, string expected)
    {
        _resolver.Resolve(header, ownerDefault).Value.ShouldBe(expected);
    }
}
