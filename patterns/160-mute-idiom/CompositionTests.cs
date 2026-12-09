using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{

    [Fact, Trait("Pattern", "Mute Idiom")]
    public void Optional_delivery_failure_is_observable_and_financial_failure_propagates()
    {
        void Offline() => throw new IOException();
        Assert.False(OptionalNotice.Send(Offline)); Assert.Throws<IOException>(Offline);
        bool UnsafeCommit() { try { Offline(); } catch (IOException) { } return true; }
        Assert.True(UnsafeCommit());
    }
}
