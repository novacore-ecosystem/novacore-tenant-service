using System.Text.Json.Nodes;
using NovaCore.BuildingBlock.Domain.ValueObjects;
using NovaCore.Tenancy.Domain.Apps;
using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.Bootstrap;

public sealed class BootstrapOwnerSettingsTests
{
    private static App CreateApp() => App.Create(
        AppCode.Create("console"),
        "Console");

    [Fact]
    public void PatchRegistration_KeepsPropertiesThatAreNotSent()
    {
        var app = CreateApp();
        app.PatchRegistration(new RegistrationSettings
        {
            RequireApproval = true,
            Fields = new RegistrationFields
            {
                Phone = new FieldRule { Required = true },
            },
        });

        app.PatchRegistration(new RegistrationSettings
        {
            Fields = new RegistrationFields
            {
                DisplayName = new FieldRule { Required = true },
            },
        });

        var registration = app.Metadata.Registration!;
        registration.RequireApproval.ShouldBe(true);
        registration.Fields!.Phone!.Required.ShouldBe(true);
        registration.Fields.DisplayName!.Required.ShouldBe(true);
        app.Revision.ShouldBe(2);
    }

    [Fact]
    public void ResetRegistration_RemovesTheKeySoTheLevelAboveDecides()
    {
        var app = CreateApp();
        app.PatchRegistration(new RegistrationSettings { RequireApproval = true });

        app.ResetRegistration();

        app.Metadata.ToJson().ShouldNotContain("registration");
    }

    [Fact]
    public void MergeResource_ChangesOnlyTheGivenKeys()
    {
        var app = CreateApp();
        var vi = LanguageCode.Create("vi");
        app.SetResource(vi, "{\"theme\":{\"color\":\"blue\",\"radius\":\"small\"}}", "{}");

        app.MergeResource(
            vi,
            JsonNode.Parse("{\"theme\":{\"color\":\"green\"}}")!.AsObject(),
            null);

        app.Resources.Single().ConfigurationJson
            .ShouldBe("{\"theme\":{\"color\":\"green\",\"radius\":\"small\"}}");
    }

    [Fact]
    public void MergeResource_NullRemovesTheKey()
    {
        var app = CreateApp();
        app.SetResource(null, "{\"a\":1,\"b\":2}", "{}");

        app.MergeResource(
            null,
            JsonNode.Parse("{\"a\":null}")!.AsObject(),
            null);

        app.Resources.Single().ConfigurationJson.ShouldBe("{\"b\":2}");
    }

    [Fact]
    public void MergeResource_WithoutStoredContent_CreatesIt()
    {
        var app = CreateApp();

        app.MergeResource(
            null,
            JsonNode.Parse("{\"a\":1}")!.AsObject(),
            JsonNode.Parse("{\"hello\":\"Hi\"}")!.AsObject());

        var resource = app.Resources.Single();
        resource.ConfigurationJson.ShouldBe("{\"a\":1}");
        resource.DictionaryJson.ShouldBe("{\"hello\":\"Hi\"}");
    }
}
