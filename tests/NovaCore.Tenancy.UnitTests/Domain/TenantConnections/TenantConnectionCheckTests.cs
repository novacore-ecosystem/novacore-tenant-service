using NovaCore.Tenancy.Domain.TenantConnections;

namespace NovaCore.Tenancy.UnitTests.Domain.TenantConnections;

public sealed class TenantConnectionCheckTests
{
    private static TenantConnection NewConnection() => TenantConnection.Create(
        Guid.CreateVersion7(),
        Guid.CreateVersion7(),
        ConnectionName.Create("default"),
        DataProvider.PostgreSql,
        EncryptedValue.Create("v1.cipher"));

    [Fact]
    public void NewConnection_IsNotChecked()
    {
        var connection = NewConnection();

        connection.LastCheckStatus.ShouldBeNull();
        connection.LastCheckedAt.ShouldBeNull();
    }

    [Fact]
    public void RecordCheck_Failed_KeepsTheReason()
    {
        var connection = NewConnection();
        var at = new DateTime(2026, 12, 22, 10, 0, 0, DateTimeKind.Utc);

        connection.RecordCheck(ConnectionCheckStatus.Failed, at, "refused");

        connection.LastCheckStatus.ShouldBe(ConnectionCheckStatus.Failed);
        connection.LastCheckedAt.ShouldBe(at);
        connection.LastCheckError.ShouldBe("refused");
    }

    [Fact]
    public void RecordCheck_Succeeded_DropsTheReason()
    {
        var connection = NewConnection();
        connection.RecordCheck(ConnectionCheckStatus.Failed, DateTime.UtcNow, "refused");

        connection.RecordCheck(ConnectionCheckStatus.Succeeded, DateTime.UtcNow, "ignored");

        connection.LastCheckStatus.ShouldBe(ConnectionCheckStatus.Succeeded);
        connection.LastCheckError.ShouldBeNull();
    }

    [Fact]
    public void Repoint_ClearsTheCheck()
    {
        var connection = NewConnection();
        connection.RecordCheck(ConnectionCheckStatus.Succeeded, DateTime.UtcNow, null);

        connection.Repoint(DataProvider.PostgreSql, EncryptedValue.Create("v1.other"));

        connection.LastCheckStatus.ShouldBeNull();
        connection.LastCheckedAt.ShouldBeNull();
        connection.LastCheckError.ShouldBeNull();
    }
}
