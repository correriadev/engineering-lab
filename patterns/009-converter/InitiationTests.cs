using Pix.Lessons.Core.Initiation;

namespace Pix.Lessons.Core.Tests;

public class InitiationTests
{

    [Theory]
    [InlineData(1)]
    [InlineData(8099)]
    public void ConverterPreservesCents(long cents)
    {
        var reais = new Money(cents).Reais;
        Assert.Equal(cents, Money.FromReais(reais).Cents);
        Assert.NotEqual(cents, decimal.Truncate(reais / 100m * 100m));
    }
}
