namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);

public sealed record TrackingText(string Label, long AsOf)
{
    public static TrackingText From(PaymentView p, long asOf) =>
        new(p.Status switch { "settled" => "Payment confirmed", "rejected" => "Payment rejected",
            _ => "Awaiting confirmation" }, asOf);
}
