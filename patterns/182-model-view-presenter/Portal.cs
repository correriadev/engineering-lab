namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public interface IReconciliationView { void Show(string text); }
public sealed class ReconciliationPresenter(IReconciliationView view)
{
    public void Present(PaymentView? value) => view.Show(value?.Status ?? "no data");
}
public interface IPageDriver { string Read(string selector); void Click(string selector); }
