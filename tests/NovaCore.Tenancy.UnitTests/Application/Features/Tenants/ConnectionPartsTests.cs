using NovaCore.Tenancy.Application.Features.Tenants.Common;

namespace NovaCore.Tenancy.UnitTests.Application.Features.Tenants;

public sealed class ConnectionPartsTests
{
    private const string _stored = "Host=db;Port=5432;Database=accounts;Username=app;Password=secret-pass;SSL Mode=Require";

    [Fact]
    public void Read_SplitsPartsAndMasksThePassword()
    {
        var parts = ConnectionParts.Read(_stored);

        parts.ShouldNotBeNull();
        parts.Host.ShouldBe("db");
        parts.Port.ShouldBe(5432);
        parts.Database.ShouldBe("accounts");
        parts.Username.ShouldBe("app");
        parts.MaskedPassword!.ShouldNotContain("secret");
        parts.Options.ShouldContain(x => x.Key.Equals("SSL Mode", StringComparison.OrdinalIgnoreCase) && x.Value == "Require");
    }

    [Fact]
    public void Read_AcceptsSynonymKeys()
    {
        var parts = ConnectionParts.Read("Server=h;User Id=u;Initial Catalog=d;Pwd=p");

        parts.ShouldNotBeNull();
        parts.Host.ShouldBe("h");
        parts.Username.ShouldBe("u");
        parts.Database.ShouldBe("d");
    }

    [Fact]
    public void Build_KeepsTheStoredPasswordWhenNoneIsSent()
    {
        var input = new ConnectionPartsInput("other", 5433, "accounts", "app", null, null);

        var result = ConnectionParts.Build(input, _stored);

        result.ShouldContain("Host=other");
        result.ShouldContain("Password=secret-pass");
    }

    [Fact]
    public void Build_UsesTheNewPasswordWhenSent()
    {
        var input = new ConnectionPartsInput("db", 5432, "accounts", "app", "new-pass", null);

        var result = ConnectionParts.Build(input, _stored);

        result.ShouldContain("Password=new-pass");
        result.ShouldNotContain("secret-pass");
    }

    [Fact]
    public void Build_DropsSynonymsOfTheStoredKeys()
    {
        var input = new ConnectionPartsInput("h", null, "d", "u", "p", null);

        var result = ConnectionParts.Build(input, "Server=old;User Id=old;Pwd=old");

        result.ShouldNotContain("Server=");
        result.ShouldNotContain("User Id");
    }
}
