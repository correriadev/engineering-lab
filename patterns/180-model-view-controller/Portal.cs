namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);

public sealed class ReceiptController(Func<string, PaymentView> query)
{
    public string Render(string id, Func<PaymentView,string> view) => view(query(id));
}
