using System.Text.Json;
using Pix.Lessons.Core.Contracts;

namespace Pix.Lessons.Core.Tests;

public class ParticipantTests
{
    private static readonly CallContext Context = new("trace-a", DateTimeOffset.UnixEpoch.AddMinutes(1));
    private const string Settled = """{"endToEndId":"E1","valorCentavos":8000,"status":"liquidado","novo":true}""";

    [Theory]
    [InlineData("SET", Outcome.Settled)]
    [InlineData("REJ", Outcome.Rejected)]
    [InlineData("REV2", Outcome.Unknown)]
    public void AdapterMapsOnlyKnownStatuses(string code, Outcome expected)
    {
        Assert.Equal(expected, Boundary.Translate(code));
        if (expected == Outcome.Unknown)
            Assert.NotEqual(expected, code == "REJ" ? Outcome.Rejected : Outcome.Settled);
    }

    [Fact]
    public void AntiCorruptionLayerNormalizesBothProviders()
    {
        var one = Boundary.ProviderA("E1", 8000, "SET");
        var two = Boundary.ProviderB("E1", 80.00m, "approved");
        Assert.Equal(one, two);
        Assert.NotEqual(two.Outcome, Boundary.Translate("approved"));
    }

    [Fact]
    public void BusinessDelegateKeepsChannelResolutionConsistent()
    {
        var directory = new Dictionary<string, string> { ["pix@lab"] = "B" };
        var service = new DestinationDelegate(key => directory[key]);
        var app = (Func<string, string>)service.For;
        var portal = (Func<string, string>)service.For;
        var copiedPortal = new Dictionary<string, string>(directory);
        directory["pix@lab"] = "C";
        Assert.Equal("C", app("pix@lab"));
        Assert.Equal(app("pix@lab"), portal("pix@lab"));
        Assert.NotEqual(app("pix@lab"), copiedPortal["pix@lab"]);
    }

    [Fact]
    public async Task ContextObjectPreservesInterleavedRequests()
    {
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var shared = Context;
        async Task<(string PerCall, string Shared)> Observe(CallContext own)
        {
            shared = own;
            await gate.Task;
            return (own.CorrelationId, shared.CorrelationId);
        }
        var earlier = Observe(Context);
        var later = Observe(Context with { CorrelationId = "trace-b" });
        gate.SetResult();
        Assert.Equal(("trace-a", "trace-b"), await earlier);
        Assert.Equal(("trace-b", "trace-b"), await later);
    }

    [Fact]
    public void DtoExcludesInternalReservationKey()
    {
        var row = new StoredPayment("P1", 8000, "private-key");
        using var response = JsonDocument.Parse(JsonSerializer.Serialize(PaymentView.From(row)));
        Assert.Equal(new[] { "Cents", "Id" }, response.RootElement.EnumerateObject().Select(p => p.Name).Order());
        Assert.Contains("private-key", JsonSerializer.Serialize(row));
    }

    [Fact]
    public void DynamicProxyPreservesCancellationAndObservesCall()
    {
        var seen = new List<string>();
        var wrapped = TracingProxy.Wrap(new StatusStub(_ => Outcome.Settled), seen.Add);
        var cancelled = new CancellationToken(canceled: true);
        Assert.Throws<OperationCanceledException>(() => wrapped.Lookup("E1", Context, cancelled));
        Assert.Equal(nameof(IStatusPort.Lookup), Assert.Single(seen));
        static Outcome Suppress(Func<Outcome> handler)
        {
            try { return handler(); } catch (OperationCanceledException) { return Outcome.Settled; }
        }
        Assert.Equal(Outcome.Settled, Suppress(() => wrapped.Lookup("E1", Context, cancelled)));
    }

    [Fact]
    public void FacadeExposesMissingReceipt()
    {
        var summary = new QueryFacade(new StatusStub(_ => Outcome.Settled), _ => null).Get("E1", Context);
        Assert.Equal(Outcome.Settled, summary.Outcome);
        Assert.Null(summary.Receipt);
        var fabricated = summary with { Receipt = summary.Receipt ?? "received" };
        Assert.NotNull(fabricated.Receipt);
    }

    [Fact]
    public void GatewayLooksUpIdentityAfterLostResponse()
    {
        var external = new Dictionary<string, ExternalResult>();
        void CommitThenLoseResponse(string id, long cents)
        {
            external.TryAdd(id, new(id, cents, Outcome.Settled));
            throw new TimeoutException();
        }
        var gateway = new SettlementGateway(CommitThenLoseResponse, id => external[id]);
        gateway.Send("E1", 8000);
        gateway.Send("E1", 8000);
        Assert.Single(external);
        gateway.Send(Guid.NewGuid().ToString(), 8000);
        Assert.Equal(16000, external.Values.Sum(p => p.Cents));
    }

    [Fact]
    public void ProxyPartitionsCacheByDocumentAndOwner()
    {
        int reads = 0;
        var cache = new ReceiptProxy(id => { reads++; return $"receipt:{id}"; });
        Assert.Equal(cache.Get("A", "P1", "A"), cache.Get("A", "P1", "A"));
        Assert.Equal(1, reads);
        Assert.Throws<UnauthorizedAccessException>(() => cache.Get("A", "P1", "B"));
        Assert.Equal("receipt:P2", cache.Get("B", "P2", "B"));
        string? shared = null;
        string GlobalCache(string id) => shared ??= $"receipt:{id}";
        Assert.Equal(GlobalCache("P1"), GlobalCache("P2"));
    }

    [Fact]
    public void SeparatedInterfaceAllowsAlternateImplementations()
    {
        IStatusPort[] ports = [new WireStatusPort(_ => Settled), new StatusStub(_ => Outcome.Settled)];
        foreach (var port in ports)
            Assert.Equal(Outcome.Settled, new QueryFacade(port, _ => null).Get("E1", Context).Outcome);
        // The coupled consumer's signature prevents substituting a wire adapter.
        Func<StatusStub, Outcome> coupled = stub => stub.Lookup("E1", Context, default);
        Assert.False(coupled.Method.GetParameters()[0].ParameterType.IsAssignableFrom(typeof(WireStatusPort)));
    }

    [Fact]
    public void ServiceStubFacesIndependentWireExamples()
    {
        var responses = new Queue<Func<string>>();
        responses.Enqueue(() => throw new TimeoutException());
        responses.Enqueue(() => """{"endToEndId":"E1","valorCentavos":8000,"status":"rejeitado","v":2}""");
        var stub = new WireStatusPort(_ => responses.Dequeue()());
        Assert.Throws<TimeoutException>(() => stub.Lookup("E1", Context, default));
        Assert.Equal(Outcome.Rejected, stub.Lookup("E1", Context, default));
        Assert.Throws<JsonException>(() => SettlementReader.Read("""{"id":"E1","amount":80}"""));
    }

    [Fact]
    public void TolerantReaderAcceptsExtrasRequiresIdentity()
    {
        Assert.Equal(Outcome.Settled, SettlementReader.Read(Settled).Outcome);
        const string missing = """{"valorCentavos":8000,"status":"liquidado"}""";
        Assert.Throws<JsonException>(() => SettlementReader.Read(missing));
        using var loose = JsonDocument.Parse(missing);
        Assert.Equal("liquidado", loose.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public void VirtualProxyDefersDocumentLoad()
    {
        int reads = 0;
        string Fetch(string id) { reads++; return $"receipt:{id}"; }
        var ids = Enumerable.Range(0, 100).Select(i => i.ToString()).ToArray();
        var page = ids.Select(id => new VirtualReceipt(id, Fetch)).ToArray();
        Assert.Equal(0, reads);
        Assert.Equal("receipt:77", page[77].Open());
        Assert.Equal("receipt:77", page[77].Open());
        Assert.Equal(1, reads);
        _ = ids.Select(Fetch).ToArray();
        Assert.Equal(101, reads);
    }
}
