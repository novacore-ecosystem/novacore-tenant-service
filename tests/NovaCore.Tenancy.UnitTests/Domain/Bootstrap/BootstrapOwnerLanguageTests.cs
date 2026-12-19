using NovaCore.Tenancy.Domain.Apps;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.Bootstrap;

public sealed class BootstrapOwnerLanguageTests
{
    private static App CreateApp() => App.Create(
        AppCode.Create("console"),
        "Console");

    [Fact]
    public void PatchLanguage_SetsTheDefaultAndKeepsOtherGroups()
    {
        var app = CreateApp();
        app.PatchRegistration(new RegistrationSettings { RequireApproval = true });

        app.PatchLanguage(new LanguageSettings { DefaultLanguage = "vi" });

        app.Metadata.Language!.DefaultLanguage.ShouldBe("vi");
        app.Metadata.Registration!.RequireApproval.ShouldBe(true);
    }

    [Fact]
    public void PatchLanguage_WithoutValue_KeepsTheStoredOne()
    {
        var app = CreateApp();
        app.PatchLanguage(new LanguageSettings { DefaultLanguage = "vi" });

        app.PatchLanguage(new LanguageSettings());

        app.Metadata.Language!.DefaultLanguage.ShouldBe("vi");
    }

    [Fact]
    public void ResetLanguage_RemovesTheGroupOnly()
    {
        var app = CreateApp();
        app.PatchRegistration(new RegistrationSettings { RequireApproval = true });
        app.PatchLanguage(new LanguageSettings { DefaultLanguage = "vi" });

        app.ResetLanguage();

        app.Metadata.Language.ShouldBeNull();
        app.Metadata.Registration!.RequireApproval.ShouldBe(true);
    }
}
