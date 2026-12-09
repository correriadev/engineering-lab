using System.Reflection;
using System.Runtime.ExceptionServices;

namespace InstantPayments.Lessons.Core.Contracts;

public enum Outcome { Unknown, Rejected, Settled }

public sealed record CallContext(string CorrelationId, DateTimeOffset Deadline);
public interface IStatusPort
{
    Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken);
}

public class TracingProxy : DispatchProxy
{
    private IStatusPort target = null!;
    private Action<string> record = null!;
    public static IStatusPort Wrap(IStatusPort target, Action<string> record)
    {
        var port = Create<IStatusPort, TracingProxy>();
        var proxy = (TracingProxy)port;
        proxy.target = target;
        proxy.record = record;
        return port;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);
        record(targetMethod.Name);
        try { return targetMethod.Invoke(target, args); }
        catch (TargetInvocationException e) when (e.InnerException is not null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }
}

public sealed class StatusStub(Func<string, Outcome> query) : IStatusPort
{
    public Outcome Lookup(string id, CallContext context, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return query(id);
    }
}
