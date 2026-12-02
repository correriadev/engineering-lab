using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Pix.Participant;

// Diagnostic metadata for the lab, bounded independently of the financial ledger.
public sealed record TraceObservation(string Method, string TraceId, string SpanId, string ParentSpanId);

public sealed class TraceJournal(int capacity = 4096)
{
    private readonly Queue<TraceObservation> recent = [];
    private readonly object gate = new();

    public void Observe(string method, Activity? request)
    {
        if (request is not { IdFormat: ActivityIdFormat.W3C } || capacity <= 0) return;
        var observation = new TraceObservation(method, request.TraceId.ToHexString(),
            request.SpanId.ToHexString(), request.ParentSpanId.ToHexString());
        lock (gate)
        {
            if (recent.Count == capacity) recent.Dequeue();
            recent.Enqueue(observation);
        }
    }

    public TraceObservation[] For(string traceId)
    {
        lock (gate) return recent.Where(item => item.TraceId == traceId).ToArray();
    }
}

public static class ParticipantTraceRoutes
{
    private static readonly ConditionalWeakTable<WebApplication, TraceJournal> Journals = new();
    public static RouteGroupBuilder SettlementRoutesWithTrace(this WebApplication app, string path = "/settlements")
    {
        var journal = Journals.GetValue(app, _ => new TraceJournal());
        if (path == "/settlements") app.MapGet("/lab/traces/{traceId}", (string traceId) => Results.Ok(journal.For(traceId)));
        var group = app.MapGroup(path);
        group.AddEndpointFilter(async (invocation, next) =>
        {
            // Record before a simulated post-commit loss aborts the HTTP response.
            journal.Observe(invocation.HttpContext.Request.Method, Activity.Current);
            return await next(invocation);
        });
        return group;
    }
}
