using InstantPayments.Lessons.Core.Settlement;

namespace InstantPayments.Lessons.Core.Tests;

public sealed class SettlementTests
{
    private static readonly Change Paid = new("E1", "P1", Phase.Settled, 8000);

    [Fact]
    public void MementoRestoresOnlyTheUnsubmittedDraft()
    {
        var draft = new PaymentDraft { To = "B", Cents = 8000 };
        var saved = draft.Save();
        draft.To = "C";
        draft.Restore(saved);
        Assert.Equal("B", draft.To);
        var external = new LedgerReadModel(10000);
        external.On(Paid);
        var unsafeBalances = new Stack<long>();
        long localAvailable = 10000;
        void DebitKeepingUndo(long cents)
        {
            unsafeBalances.Push(localAvailable);
            localAvailable -= cents;
        }
        DebitKeepingUndo(8000);
        localAvailable = unsafeBalances.Pop();
        Assert.Equal(10000, localAvailable);
        Assert.Equal(2000, external.Available);
    }
}
