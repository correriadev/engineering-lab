using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    private class UntypedFixture { public UntypedFixture Amount(long cents) => this; }
    private sealed class AccountFixture : UntypedFixture { }
    [Fact]
    public void CrtpPreservesSpecificBuilderType()
    {
        KeyFixture configured = new KeyFixture().WithAmount(new(123)).ToKey("a@lab");
        Assert.Equal(123, configured.Amount.Cents);
        Assert.Equal("a@lab", configured.Key);
        var loose = new UntypedFixture().Amount(123);
        Assert.Throws<InvalidCastException>(() => (AccountFixture)loose);
    }
}
