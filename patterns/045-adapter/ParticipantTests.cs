using Pix.Lessons.Core.Contracts;

namespace Pix.Lessons.Core.Tests;

public class ParticipantTests
{

    [Theory]
    [InlineData("SET", Outcome.Settled)]
    [InlineData("REJ", Outcome.Rejected)]
    [InlineData("REV2", Outcome.Unknown)]
    public void AdapterMapsOnlyKnownStatuses(string code, Outcome expected)
    {
        Assert.Equal(expected, Boundary.Translate(code));
        if (expected == Outcome.Unknown)
            Assert.NotEqual(expected, code == "REJ" ? Outcome.Rejected : Outcome.Settled);
    }
}
