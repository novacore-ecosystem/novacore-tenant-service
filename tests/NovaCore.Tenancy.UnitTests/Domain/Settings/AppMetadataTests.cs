using NovaCore.BuildingBlock.Domain.Metadata;
using NovaCore.Tenancy.Domain.Enums;
using NovaCore.Tenancy.Domain.Settings;

namespace NovaCore.Tenancy.UnitTests.Domain.Settings;

public sealed class AppMetadataTests
{
    [Fact]
    public void RoundTrip_KeepsNestedRules()
    {
        var metadata = new AppMetadata
        {
            Registration = new RegistrationSettings
            {
                RequireApproval = true,
                Fields = new RegistrationFields
                {
                    Phone = new FieldRule
                    {
                        Required = true,
                        Timing = FieldTiming.AtRegistration,
                    },
                },
            },
        };

        var restored = MetadataBase.FromJson<AppMetadata>(metadata.ToJson());

        restored.Registration!.RequireApproval.ShouldBe(true);
        restored.Registration.Fields!.Phone!.Timing.ShouldBe(
            FieldTiming.AtRegistration);
    }

    [Fact]
    public void UnsetKeys_AreAbsentFromJson()
    {
        var metadata = new AppMetadata
        {
            Branding = new BrandingSettings
            {
                LogoUrl = "https://x/logo.png",
            },
        };

        var json = metadata.ToJson();

        json.ShouldContain("branding");
        json.ShouldNotContain("registration");
        json.ShouldNotContain("BusinessName");
    }

    [Fact]
    public void UnknownKeys_SurviveRoundTrip()
    {
        var restored = MetadataBase.FromJson<AppMetadata>("{\"legacy\":{\"a\":1}}");

        restored.ToJson().ShouldContain("legacy");
    }
}
