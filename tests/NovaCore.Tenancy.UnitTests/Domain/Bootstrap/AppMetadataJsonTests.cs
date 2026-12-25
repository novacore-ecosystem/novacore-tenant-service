using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.Bootstrap;

public sealed class AppMetadataJsonTests
{
    [Fact]
    public void ToJson_WritesTheLanguageGroupWithCamelCaseKeys()
    {
        var metadata = new AppMetadata
        {
            Language = new LanguageSettings { DefaultLanguage = "vi" },
        };

        metadata.ToJson().ShouldBe("{\"language\":{\"defaultLanguage\":\"vi\"}}");
    }

    [Fact]
    public void ToJson_WritesTheRegistrationGroupWithCamelCaseKeys()
    {
        var metadata = new AppMetadata
        {
            Registration = new RegistrationSettings
            {
                RequireApproval = true,
                Fields = new RegistrationFields { Phone = new FieldRule { Required = true } },
            },
        };

        var json = metadata.ToJson();

        json.ShouldContain("\"requireApproval\":true");
        json.ShouldContain("\"phone\":{\"required\":true");
    }
}
