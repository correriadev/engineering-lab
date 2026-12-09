using InstantPayments.Lessons.Core.Contracts;

namespace InstantPayments.Lessons.Core.Tests;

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
