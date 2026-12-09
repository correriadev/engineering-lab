using InstantPayments.Lessons.Core.Initiation;

namespace InstantPayments.Lessons.Core.Tests;

public class InitiationTests
{

    [Fact]
    public void MoneyAccumulatesExactCents()
    {
        var total = new Money(0);
        double approximation = 0;
        for (int i = 0; i < 10; i++)
        {
            total += Money.FromReais(0.01m);
            approximation += 0.01;
        }
        Assert.Equal(0.10m, total.Reais);
        Assert.NotEqual(0.10, approximation);
        Assert.Throws<ArgumentOutOfRangeException>(() => Money.FromReais(0.001m));
    }
}
