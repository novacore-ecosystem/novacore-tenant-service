using NovaCore.Tenancy.Domain.TenantConnections;

namespace NovaCore.Tenancy.UnitTests.Domain.TenantConnections;

public sealed class TenantConnectionNoteTests
{
    private static TenantConnection NewConnection() => TenantConnection.Create(
        Guid.CreateVersion7(),
        Guid.CreateVersion7(),
        ConnectionName.Create("default"),
        DataProvider.PostgreSql,
        EncryptedValue.Create("v1.cipher"));

    [Fact]
    public void ChangeNote_TrimsTheText()
    {
        var connection = NewConnection();

        connection.ChangeNote("  read replica  ");

        connection.Note.ShouldBe("read replica");
    }

    [Fact]
    public void ChangeNote_BlankClearsTheNote()
    {
        var connection = NewConnection();
        connection.ChangeNote("kept");

        connection.ChangeNote("   ");

        connection.Note.ShouldBeNull();
    }

    [Fact]
    public void ChangeNote_TooLong_Throws()
    {
        var connection = NewConnection();

        Should.Throw<Exception>(
            () => connection.ChangeNote(new string('a', TenantConnection.MaxNoteLength + 1)));
    }

    [Fact]
    public void ChangeNote_KeepsTheCheckResult()
    {
        var connection = NewConnection();
        connection.RecordCheck(ConnectionCheckStatus.Succeeded, DateTime.UtcNow, null);

        connection.ChangeNote("note");

        connection.LastCheckStatus.ShouldBe(ConnectionCheckStatus.Succeeded);
    }
}
