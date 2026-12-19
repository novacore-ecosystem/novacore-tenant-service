using NovaCore.Tenancy.Application.Features.Bootstrap.Common;
using NovaCore.Tenancy.Application.Features.Bootstrap.DTOs;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Bootstrap;

public sealed class AppBootstrapBuilderTests
{
    private readonly AppBootstrapBuilder _builder = new();

    private static BootstrapLayerDto Layer(
        int revision,
        string metadata = "{}",
        params BootstrapResourceDto[] resources) => new(
            revision,
            metadata,
            resources);

    [Fact]
    public void Build_HigherLayerOverridesOnlyItsKeys()
    {
        var app = Layer(
            1,
            "{}",
            new BootstrapResourceDto(
                null,
                "{}",
                "{\"home.title\":\"Hello\",\"home.sub\":\"Sub\"}"));
        var client = Layer(
            2,
            "{}",
            new BootstrapResourceDto(
                null,
                "{}",
                "{\"home.title\":\"Custom\"}"));

        var result = _builder.Build([app, client], null);

        result.Dictionary["home.title"]!.GetValue<string>().ShouldBe("Custom");
        result.Dictionary["home.sub"]!.GetValue<string>().ShouldBe("Sub");
    }

    [Fact]
    public void Build_LanguageContentWinsOverFallbackInSameLayer()
    {
        var layer = Layer(
            1,
            "{}",
            new BootstrapResourceDto(
                null,
                "{}",
                "{\"a\":\"en\",\"b\":\"en\"}"),
            new BootstrapResourceDto(
                "vi",
                "{}",
                "{\"a\":\"vi\"}"));

        var result = _builder.Build([layer], "vi");

        result.Dictionary["a"]!.GetValue<string>().ShouldBe("vi");
        result.Dictionary["b"]!.GetValue<string>().ShouldBe("en");
    }

    [Fact]
    public void Build_NestedSettingsMergeDeeply()
    {
        var app = Layer(
            1,
            "{\"registration\":{\"requireApproval\":false,\"fields\":{\"phone\":{\"required\":false}}}}");
        var tenantApp = Layer(
            1,
            "{\"registration\":{\"fields\":{\"phone\":{\"required\":true}}}}");

        var result = _builder.Build([app, tenantApp], null);

        result.Settings["registration"]!["requireApproval"]!
            .GetValue<bool>()
            .ShouldBeFalse();
        result.Settings["registration"]!["fields"]!["phone"]!["required"]!
            .GetValue<bool>()
            .ShouldBeTrue();
    }

    [Fact]
    public void Build_VersionChangesWhenAnyLayerChanges()
    {
        var before = _builder.Build(
            [Layer(1), Layer(2), Layer(3)],
            null).Version;
        var after = _builder.Build(
            [Layer(1), Layer(2), Layer(4)],
            null).Version;

        before.ShouldBe("1.2.3");
        after.ShouldNotBe(before);
    }

    [Fact]
    public void FindDefaultLanguage_TakesTheHighestLevelThatSetsOne()
    {
        var layers = new[]
        {
            Layer(1, """{"language":{"defaultLanguage":"vi"}}"""),
            Layer(1, "{}"),
            Layer(1, """{"language":{"defaultLanguage":"en"}}"""),
            Layer(1, "{}"),
        };

        AppBootstrapBuilder.FindDefaultLanguage(layers).ShouldBe("en");
        AppBootstrapBuilder.FindDefaultLanguage([Layer(1)]).ShouldBeNull();
    }
}
