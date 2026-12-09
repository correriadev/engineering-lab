namespace InstantPayments.Lessons.Operations.Portal;

public sealed record PaymentView(string Id, string Status, long Cents, int Version);
public sealed class ReloadIntent
{
    private int latest;
    public PaymentView? Current { get; private set; }
    public int Request() => ++latest;
    public void Received(int request, PaymentView result) { if (request == latest) Current = result; }
}
