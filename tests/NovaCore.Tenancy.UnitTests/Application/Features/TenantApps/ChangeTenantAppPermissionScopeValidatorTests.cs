using NovaCore.Tenancy.Application.Features.TenantApps.Commands.ChangeTenantAppPermissionScope;

namespace NovaCore.Tenancy.UnitTests.Application.Features.TenantApps;

public sealed class ChangeTenantAppPermissionScopeValidatorTests
{
    private readonly ChangeTenantAppPermissionScopeValidator _validator = new();

    [Theory]
    [InlineData("tenant-service:tenants:view")]
    [InlineData("content:view")]
    public void Validate_AcceptsServiceKeys(string key)
    {
        var command = new ChangeTenantAppPermissionScopeCommand(Guid.CreateVersion7(), [key], []);

        _validator.Validate(command).IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("Tenants:View")]
    [InlineData("view")]
    [InlineData("a:b:c:d")]
    public void Validate_RejectsMalformedKeys(string key)
    {
        var command = new ChangeTenantAppPermissionScopeCommand(Guid.CreateVersion7(), [key], []);

        _validator.Validate(command).IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Validate_RejectsKeyGrantedAndRevoked()
    {
        var command = new ChangeTenantAppPermissionScopeCommand(
            Guid.CreateVersion7(),
            ["a:b:view"],
            ["a:b:view"]);

        _validator.Validate(command).IsValid.ShouldBeFalse();
    }
}
