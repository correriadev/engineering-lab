using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

    [Fact]
    public void EventSourcingRebuildsStateWithoutNewTransfer()
    {
        Change[] history = [Paid, Paid, Paid with { EventId = "E2", PaymentId = "P2", Cents = 1000 }];
        Assert.Equal(1000, LedgerReadModel.Replay(10000, history).Available);
        var externalCalls = new List<string>();
        foreach (var entry in history) externalCalls.Add(entry.PaymentId); // Effectful replay sends P1 twice.
        Assert.Equal(2, externalCalls.Count(x => x == "P1"));
    }
}
