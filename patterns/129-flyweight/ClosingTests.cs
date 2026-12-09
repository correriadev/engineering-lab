using InstantPayments.Lessons.Operations.Closing;

namespace InstantPayments.Lessons.Operations.Tests;

public class ClosingTests
{

    [Fact, Trait("Pattern", "Flyweight")]
    public void Amount_is_extrinsic_while_immutable_institution_is_shared()
    {
        var pool = new Institutions();
        var debit = pool.Entry("PSP", 8000);
        var refund = pool.Entry("PSP", 2000);
        Assert.Same(debit.Institution, refund.Institution);
        Assert.Equal(8000, debit.Cents);
        Assert.Equal(2000, refund.Cents);
        var entriesByInstitution = new Dictionary<string, Entry> { ["PSP"] = debit };
        Assert.NotEqual(refund.Cents, entriesByInstitution["PSP"].Cents);
    }
}
