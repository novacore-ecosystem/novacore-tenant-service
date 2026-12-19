using NovaCore.Tenancy.Domain.Tenants.ValueObjects;

using NovaCore.Tenancy.Application.Features.Tenants.Commands.PatchTenantStorage;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Tenants;

public sealed class PatchTenantStorageValidatorTests
{
    private readonly PatchTenantStorageValidator _validator = new();

    private static PatchTenantStorageCommand Command(StorageSettings patch)
        => new(Guid.CreateVersion7(), patch);

    [Fact]
    public void OnlyOnePropertySent_IsValid()
    {
        var result = _validator.Validate(Command(new StorageSettings
        {
            QuotaBytes = 1024,
        }));

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void NonPositiveQuota_IsInvalid(long quota)
    {
        var result = _validator.Validate(Command(new StorageSettings
        {
            QuotaBytes = quota,
        }));

        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void NonPositiveMaxFileSize_IsInvalid()
    {
        var result = _validator.Validate(Command(new StorageSettings
        {
            MaxFileSizeBytes = 0,
        }));

        result.IsValid.ShouldBeFalse();
    }
}
