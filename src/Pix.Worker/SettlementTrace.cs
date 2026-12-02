using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Pix.Worker;

internal static class SettlementTrace
{
    private const string Name = "EngineeringLab.Pix.Settlement";
    private static readonly ActivitySource Source = new(Name);
    // Propagation must also work without an exporter. Other listeners can independently request full spans.
    private static readonly ActivityListener Listener = new()
    {
        ShouldListenTo = source => source.Name == Name,
        Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.PropagationData
    };

    static SettlementTrace() => ActivitySource.AddActivityListener(Listener);

    public static Activity Start(string operation, ActivityKind kind, string? parent, ILogger logger, bool redelivered = false)
    {
        ActivityContext.TryParse(parent, null, isRemote: true, out var upstream);
        var span = Source.StartActivity(operation, kind, upstream)
            ?? throw new InvalidOperationException("Pix activity propagation listener unavailable.");
        span.SetTag("messaging.rabbitmq.message.redelivered", redelivered);
        logger.LogInformation("PIX_TRACE {Stage} trace={TraceId} span={SpanId} parent={ParentSpanId} redelivered={Redelivered}",
            operation, span.TraceId, span.SpanId, span.ParentSpanId, redelivered);
        return span;
    }

    public static IDictionary<string, object> Headers(Activity span) =>
        new Dictionary<string, object> { ["traceparent"] = Encoding.ASCII.GetBytes(span.Id!) };

    public static string? FromHeaders(IDictionary<string, object>? headers)
    {
        if (headers is null || !headers.TryGetValue("traceparent", out var raw)) return null;
        string? parent = raw switch
        {
            byte[] { Length: 55 } bytes => Encoding.ASCII.GetString(bytes),
            string { Length: 55 } text => text,
            _ => null
        };
        return ActivityContext.TryParse(parent, null, isRemote: true, out _) ? parent : null;
    }
}
