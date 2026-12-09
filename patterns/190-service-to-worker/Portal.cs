namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public sealed class PortalDispatcher(Func<string, PaymentView> lookup, Func<PaymentView,string> render)
{
    public string Receipt(string id) => render(lookup(id));
}
