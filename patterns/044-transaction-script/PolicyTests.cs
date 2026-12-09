using InstantPayments.Lessons.Core.Policies;

namespace InstantPayments.Lessons.Core.Tests;

public class PolicyTests
{

    [Fact]
    public void TransactionScriptCannotReserveTwiceAgainstTheSameFunds()
    {
        var script = new ReserveScript("A", 10000);
        Assert.True(script.Run("A", "P1", 8000));
        Assert.False(script.Run("A", "P2", 3000));
        Assert.Equal(2000, script.Available("A"));
        Assert.False(script.Return("P1", "D1", 6000));
        script.Settle("P1");
        Assert.True(script.Return("P1", "D1", 6000));
        Assert.False(script.Return("P1", "D2", 4000));
        Assert.False(script.Return("P1", "D1", 1000));
        Assert.Equal(8000, script.Available("A"));

        var returned = new List<long>();
        bool LegacyReturn(long cents)
        {
            // A separate script copied only the original-value check and forgot earlier returns.
            if (cents <= 0 || cents > 8000) return false;
            returned.Add(cents);
            return true;
        }
        Assert.True(LegacyReturn(6000));
        Assert.True(LegacyReturn(4000));
        Assert.Equal(10000, returned.Sum());
    }
}
