using NovaCore.Tenancy.Domain.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.ValueObjects;

public sealed class TenantCodeTests
{
    [Theory]
    [InlineData("acme_corp", true)]
    [InlineData("1acme", false)]
    [InlineData("acme-corp", false)]
    public void IsValid_ChecksSnakeCase(
        string value,
        bool expected)
        => TenantCode.IsValid(value).ShouldBe(expected);
}
