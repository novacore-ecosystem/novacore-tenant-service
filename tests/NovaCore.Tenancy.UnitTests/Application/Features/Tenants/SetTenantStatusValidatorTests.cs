using NovaCore.Tenancy.Application.Features.Tenants.Commands.SetTenantStatus;
using NovaCore.Tenancy.Domain.Tenants.Enums;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Tenants;

public sealed class SetTenantStatusValidatorTests
{
    private readonly SetTenantStatusValidator _validator = new();

    [Theory]
    [InlineData(TenantStatus.Active)]
    [InlineData(TenantStatus.Suspended)]
    [InlineData(TenantStatus.Disabled)]
    public void Validate_AcceptsKnownStatuses(TenantStatus status)
    {
        var result = _validator.Validate(new SetTenantStatusCommand(Guid.CreateVersion7(), status));

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Validate_RejectsUnknownStatusAndEmptyId()
    {
        var result = _validator.Validate(new SetTenantStatusCommand(Guid.Empty, (TenantStatus)99));

        result.Errors.Count.ShouldBe(2);
    }
}
