namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public static class PartialReceipt
{
    public static Dictionary<string,string> Project(PaymentView payment, IReadOnlySet<string> fields, Func<string> document)
    {
        var view = new Dictionary<string,string> { ["id"] = payment.Id };
        if (fields.Contains("status")) view.Add("status", payment.Status);
        if (fields.Contains("document")) view.Add("document", document());
        return view;
    }
}
