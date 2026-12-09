namespace InstantPayments.Lessons.Core.Contracts;

public enum Outcome { Unknown, Rejected, Settled }

public sealed record CallContext(string CorrelationId, DateTimeOffset Deadline);
public interface IStatusPort
{
    Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken);
}

public sealed class StatusStub(Func<string, Outcome> query) : IStatusPort
{
    public Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return query(id);
    }
}
public sealed record PaymentSummary(Outcome Outcome, string? Receipt);
public sealed class QueryFacade(IStatusPort status, Func<string, string?> receipt)
{
    public PaymentSummary Get(string id, CallContext context) =>
        new(status.Lookup(id, context, CancellationToken.None), receipt(id));
}
