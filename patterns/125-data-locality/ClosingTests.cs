using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{

    [Fact, Trait("Pattern", "Data Locality")]
    public void Contiguous_and_linked_scans_must_consume_identical_inputs()
    {
        var amounts = Enumerable.Range(1, 100000).Select(i => (long)i).ToArray();
        Locality.Node? chain = null;
        foreach (var amount in amounts) chain = new(amount, chain);
        Assert.Equal(5000050000L, Locality.Sum(amounts));
        Assert.Equal(Locality.Sum(amounts), Locality.Sum(chain));
        Assert.NotEqual(Locality.Sum(chain), Locality.Sum(amounts[..^1]));
    }
}
