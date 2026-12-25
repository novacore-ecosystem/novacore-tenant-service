using NovaCore.Tenancy.Domain.Services.ValueObjects;

namespace NovaCore.Tenancy.UnitTests.Domain.Services;

public sealed class ServiceCodeTests
{
    [Theory]
    [InlineData("chat-service")]
    [InlineData("account_service")]
    [InlineData("order")]
    [InlineData(" Chat-Service ")]
    public void IsValid_AcceptsHyphenAndUnderscore(string value)
        => ServiceCode.IsValid(value).ShouldBeTrue();

    [Theory]
    [InlineData("")]
    [InlineData("-chat")]
    [InlineData("chat-")]
    [InlineData("chat--service")]
    [InlineData("1chat")]
    [InlineData("chat service")]
    public void IsValid_RejectsMalformedValues(string value)
        => ServiceCode.IsValid(value).ShouldBeFalse();

    [Fact]
    public void Create_NormalizesToLowercase()
        => ServiceCode.Create(" Chat-Service ").Value.ShouldBe("chat-service");
}
