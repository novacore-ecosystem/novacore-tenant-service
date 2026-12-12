using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Domain.Entities.Apps;
using NovaCore.Tenancy.Domain.Entities.TenantApps;
using NovaCore.Tenancy.Domain.Settings;
using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.Entities.Bootstrap;

public sealed class BootstrapOwnerTests
{
    private static App CreateApp() => App.Create(AppCode.Create("console"), "Console");

    [Fact]
    public void SetMetadata_RaisesRevision()
    {
        var app = CreateApp();

        app.SetMetadata(new AppMetadata { Branding = new BrandingSettings { BusinessName = "Nova" } });

        app.Revision.ShouldBe(1);
    }

    [Fact]
    public void SetResource_SameLanguageTwice_ReplacesAndRaisesRevisionEachTime()
    {
        var app = CreateApp();
        var vi = LanguageCode.Create("vi");

        app.SetResource(vi, "{}", "{\"a\":\"1\"}");
        app.SetResource(vi, "{}", "{\"a\":\"2\"}");

        app.Resources.ShouldHaveSingleItem().DictionaryJson.ShouldBe("{\"a\":\"2\"}");
        app.Revision.ShouldBe(2);
    }

    [Fact]
    public void SetResource_NullLanguage_IsTheFallback()
    {
        var tenantApp = TenantApp.Grant(Guid.CreateVersion7(), Guid.CreateVersion7());

        tenantApp.SetResource(null, "{}", "{}");

        tenantApp.Resources.ShouldHaveSingleItem().LanguageCode.ShouldBeNull();
    }

    [Fact]
    public void RemoveResource_Missing_KeepsRevision()
    {
        var app = CreateApp();

        app.RemoveResource(LanguageCode.Create("vi"));

        app.Revision.ShouldBe(0);
    }

    [Fact]
    public void SetResource_InvalidJson_Throws()
        => Should.Throw<Exception>(() => CreateApp().SetResource(null, "not json", "{}"));

    [Fact]
    public void ClientResource_BelongsToClient()
    {
        var client = AppClient.Create(Guid.CreateVersion7(), "web");

        client.SetResource(null, "{}", "{}");

        client.Resources.ShouldHaveSingleItem().OwnerId.ShouldBe(client.Id);
    }
}
