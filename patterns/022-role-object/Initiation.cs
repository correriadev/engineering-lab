namespace InstantPayments.Lessons.Core.Initiation;

public sealed record PayerRole(Participant Participant);
public sealed record ReceiverRole(Participant Participant);
public sealed record Participant(string Id)
{
    public PayerRole AsPayer() => new(this);
    public ReceiverRole AsReceiver() => new(this);
}
