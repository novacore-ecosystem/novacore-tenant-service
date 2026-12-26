using NovaCore.Tenancy.Domain.TenantApps;

namespace NovaCore.Tenancy.UnitTests.Domain.TenantApps;

public sealed class TenantAppNoteTests
{
    private static TenantApp NewGrant() => TenantApp.Grant(
        Guid.CreateVersion7(),
        Guid.CreateVersion7());

    [Fact]
    public void ChangeNote_TrimsTheText()
    {
        var grant = NewGrant();

        grant.ChangeNote("  pilot customer  ");

        grant.Note.ShouldBe("pilot customer");
    }

    [Fact]
    public void ChangeNote_BlankClearsTheNote()
    {
        var grant = NewGrant();
        grant.ChangeNote("kept");

        grant.ChangeNote("  ");

        grant.Note.ShouldBeNull();
    }

    [Fact]
    public void ChangeNote_TooLong_Throws()
    {
        var grant = NewGrant();

        Should.Throw<Exception>(
            () => grant.ChangeNote(new string('a', TenantApp.MaxNoteLength + 1)));
    }

    [Fact]
    public void ChangeNote_KeepsTheRevision()
    {
        var grant = NewGrant();
        var revision = grant.Revision;

        grant.ChangeNote("note");

        grant.Revision.ShouldBe(revision);
    }
}
