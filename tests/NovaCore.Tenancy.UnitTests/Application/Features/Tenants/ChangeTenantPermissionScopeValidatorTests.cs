using NovaCore.Tenancy.Application.Features.Tenants.Commands.ChangeTenantPermissionScope;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Tenants;

public sealed class ChangeTenantPermissionScopeValidatorTests
{
    private readonly ChangeTenantPermissionScopeValidator _validator = new();

    [Theory]
    [InlineData("tenant-service:tenants:view")]
    [InlineData("content:view")]
    public void Validate_AcceptsServiceKeys(string key)
    {
        var command = new ChangeTenantPermissionScopeCommand(Guid.CreateVersion7(), [key], []);

        var result = _validator.Validate(command);

        result.IsValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("Tenants:View")]
    [InlineData("view")]
    [InlineData("a:b:c:d")]
    public void Validate_RejectsMalformedKeys(string key)
    {
        var command = new ChangeTenantPermissionScopeCommand(Guid.CreateVersion7(), [key], []);

        var result = _validator.Validate(command);

        result.IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Validate_RejectsKeyGrantedAndRevoked()
    {
        var command = new ChangeTenantPermissionScopeCommand(
            Guid.CreateVersion7(),
            ["a:b:view"],
            ["a:b:view"]);

        var result = _validator.Validate(command);

        result.IsValid.ShouldBeFalse();
    }
}
