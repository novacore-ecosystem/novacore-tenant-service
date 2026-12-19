using NovaCore.Tenancy.Domain.Bootstrap.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.Common;

public sealed class SettingsPatchTests
{
    [Fact]
    public void Merge_NullPropertiesKeepStoredValues()
    {
        var current = new RegistrationSettings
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
        };
        var patch = new RegistrationSettings
        {
            Fields = new RegistrationFields
            {
                Phone = new FieldRule
                {
                    Timing = FieldTiming.AfterSignIn,
                },
            },
        };

        var merged = SettingsPatch.Merge(current, patch);

        merged.RequireApproval.ShouldBe(true);
        merged.Fields!.Phone!.Required.ShouldBe(true);
        merged.Fields.Phone.Timing.ShouldBe(FieldTiming.AfterSignIn);
    }

    [Fact]
    public void Merge_WithoutStoredGroup_ReturnsThePatch()
    {
        var patch = new RegistrationSettings { RequireApproval = false };

        var merged = SettingsPatch.Merge<RegistrationSettings>(null, patch);

        merged.RequireApproval.ShouldBe(false);
        merged.Fields.ShouldBeNull();
    }
}
