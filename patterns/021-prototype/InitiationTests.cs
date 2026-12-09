using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void PrototypeCopiesMutableNotes()
    {
        var old = new Draft("B", ["original"]);
        var next = old.CopyTo("C");
        next.Notes.Add("next");
        Assert.Single(old.Notes);
        var shallow = old with { Destination = "C" };
        shallow.Notes.Clear();
        Assert.Empty(old.Notes);
    }
}
