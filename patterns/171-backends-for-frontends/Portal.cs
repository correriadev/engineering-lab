namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public sealed record CustomerCard(string Id, string Status);
public sealed record OperatorCard(string Id, string Status, int Revision);
public static class InstantPaymentBffs
{
    public static CustomerCard Payer(PaymentView p) => new(p.Id, p.Status);
    public static OperatorCard Operations(PaymentView p) => new(p.Id, p.Status, p.Version);
}
