namespace InstantPayments.Lessons.Core.Contracts;

public enum Outcome { Unknown, Rejected, Settled }
public sealed record ExternalResult(string Id, long Cents, Outcome Outcome);

public sealed class SettlementGateway(Action<string, long> submit, Func<string, ExternalResult> lookup)
{
    public ExternalResult Send(string id, long cents)
    {
        try { submit(id, cents); }
        catch (TimeoutException) { return lookup(id); }
        return lookup(id);
    }
}
