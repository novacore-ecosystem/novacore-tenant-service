using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.Tenancy.Application.Features.Apps.Commands.SetAppResource;
using NovaCore.Tenancy.Application.Features.Apps.Commands.PatchAppLanguage;
using NovaCore.Tenancy.Application.Features.Common;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;
using NovaCore.Tenancy.Application.Features.TenantApps.Commands.RemoveTenantAppResource;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Common;

public sealed class ResourceLanguageTests
{
    [Theory]
    [InlineData("base")]
    [InlineData("BASE")]
    public void FromRoute_MapsBaseToTheSharedContent(string value)
    {
        ResourceLanguage.FromRoute(value).ShouldBeNull();
    }

    [Fact]
    public void FromRoute_KeepsALanguage()
    {
        ResourceLanguage.FromRoute("vi").ShouldBe("vi");
    }

    [Theory]
    [InlineData("vi", true)]
    [InlineData("en", true)]
    [InlineData(null, true)]
    [InlineData("fr", false)]
    [InlineData("VI", false)]
    [InlineData("", false)]
    public void RemoveValidator_IsStrictAboutTheLanguage(string? language, bool valid)
    {
        var validator = new RemoveTenantAppResourceValidator();

        var result = validator.Validate(new RemoveTenantAppResourceCommand(Guid.CreateVersion7(), language));

        result.IsValid.ShouldBe(valid);
    }

    [Fact]
    public void SetValidator_RejectsAnUnsupportedLanguage()
    {
        var validator = new SetAppResourceValidator();

        var result = validator.Validate(new SetAppResourceCommand(Guid.CreateVersion7(), "fr", null, null));

        result.IsValid.ShouldBeFalse();
    }

    [Theory]
    [InlineData("vi", true)]
    [InlineData(null, true)]
    [InlineData("fr", false)]
    public void PatchLanguageValidator_AcceptsOnlySupportedDefaults(string? language, bool valid)
    {
        var validator = new PatchAppLanguageValidator();
        var patch = new LanguageSettings { DefaultLanguage = language };

        validator.Validate(new PatchAppLanguageCommand(Guid.CreateVersion7(), patch)).IsValid.ShouldBe(valid);
    }
}
