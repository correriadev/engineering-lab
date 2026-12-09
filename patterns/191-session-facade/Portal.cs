namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public sealed record SupportBundle(PaymentView Payment,string? Notice);
public sealed class SupportFacade(Func<string, PaymentView> read, Func<string, string?> notice)
{
    public SupportBundle Open(string id) => new(read(id),notice(id));
}
