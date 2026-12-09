using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }

    [Fact, Trait("Pattern", "Arrange/Act/Assert")]
    public void Isolate_duplicate_input_from_an_unrelated_network_failure()
    {
        var accounts = Seed();
        var service = new PaymentService(accounts);
        service.Initiate("p1", "A", 8000);
        service.Initiate("p1", "A", 8000);
        Assert.Equal(2000, accounts.For("A").Available);
        // Inject an earlier fault against a faulty handler. The final balance looks right
        // even though the test never reached the duplicate operation.
        var masked = Seed();
        void UnsafeHandle(bool transportAvailable)
        {
            if (!transportAvailable) throw new IOException("network before duplicate");
            masked.For("A").Reserve(8000);
        }
        UnsafeHandle(true);
        Assert.Throws<IOException>(() => UnsafeHandle(false));
        Assert.Equal(2000, masked.For("A").Available);
        Assert.Throws<InvalidOperationException>(() => UnsafeHandle(true));
    }
}
