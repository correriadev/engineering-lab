using System.Data;
using InstantPayments.Lessons.Operations.Composition;

namespace InstantPayments.Lessons.Operations.Tests;

public class CompositionTests
{
    private static Accounts Seed()
    {
        var accounts = new Accounts(); accounts.Seed("A", 10000); return accounts;
    }

    [Fact, Trait("Pattern", "Onion Architecture")]
    public void Reservation_runs_with_an_in_memory_adapter_and_domain_types()
    {
        var store = Seed(); var core = new ReserveFunds(store, () => 0);
        Assert.Equal(2000, core.For("A", 8000).Left);
        Assert.Equal(typeof(Balance), typeof(IBalances).GetMethod("For")!.ReturnType);
        Func<System.Data.DataRow,long> coupled = row => row.Field<long>("Available");
        Assert.NotEqual(typeof(Balance), coupled.Method.GetParameters().Last().ParameterType);
    }
}
